using Device.Repository.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Wearable_Device.Services
{
    public class DataCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DataCleanupService> _logger;
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(1); // كل ساعة
        private readonly TimeSpan _dataRetentionPeriod = TimeSpan.FromHours(24); // الاحتفاظ بـ 24 ساعة فقط
        
        public DataCleanupService(
            IServiceScopeFactory scopeFactory,
            ILogger<DataCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }
        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🧹 Data Cleanup Service started");
            
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_cleanupInterval, stoppingToken);
                    
                    _logger.LogInformation("🧹 Starting data cleanup...");
                    
                    using var scope = _scopeFactory.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<DeviceDbcontext>();
                    
                    await CleanupOldReadings(context);
                    
                    _logger.LogInformation("✅ Data cleanup completed successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error during data cleanup");
                }
            }
        }
        
        private async Task CleanupOldReadings(DeviceDbcontext context)
        {
            var cutoffTime = DateTime.UtcNow.Subtract(_dataRetentionPeriod);
            
            // حذف القراءات القديمة (أقدم من 24 ساعة)
            // لكن الاحتفاظ بالقراءات اللي ليها Alerts
            var oldReadings = await context.SensorReadings
                .Where(sr => sr.TimeStamp < cutoffTime && 
                            !context.Alerts.Any(a => a.SensorReadingId == sr.Id))
                .ToListAsync();
            
            if (oldReadings.Any())
            {
                context.SensorReadings.RemoveRange(oldReadings);
                await context.SaveChangesAsync();
                
                _logger.LogInformation($"🗑️ Deleted {oldReadings.Count} old sensor readings (older than {cutoffTime:yyyy-MM-dd HH:mm:ss})");
            }
            else
            {
                _logger.LogInformation("✅ No old readings to delete");
            }
        }
    }
}
