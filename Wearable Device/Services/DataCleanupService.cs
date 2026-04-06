using Device.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Wearable_Device.Services
{
    public class DataCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DataCleanupService> _logger;

        // بيشتغل كل ساعة
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromMinutes(5);

        // بيحذف القراءات الأقدم من 24 ساعة
        private readonly TimeSpan _dataRetentionPeriod = TimeSpan.FromHours(1);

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

            // جيب آخر قراءة لكل Sensor
            var lastReadingIdsPerSensor = await context.SensorReadings
                .GroupBy(sr => sr.SensorId)
                .Select(g => g.OrderByDescending(sr => sr.TimeStamp)
                              .First().Id)
                .ToListAsync();

            // جيب الـ IDs بس من غير ما تجيب البيانات كلها في الميموري
            var idsToDelete = await context.SensorReadings
                .Where(sr =>
                    sr.TimeStamp < cutoffTime &&
                    !context.Alerts.Any(a => a.SensorReadingId == sr.Id) &&
                    !lastReadingIdsPerSensor.Contains(sr.Id))
                .Select(sr => sr.Id)
                .ToListAsync();

            if (!idsToDelete.Any())
            {
                _logger.LogInformation("✅ No old readings to delete");
                return;
            }

            // احذف على batches عشان متضغطش على الـ DB
            int batchSize = 500;
            int deletedCount = 0;

            for (int i = 0; i < idsToDelete.Count; i += batchSize)
            {
                var batch = idsToDelete.Skip(i).Take(batchSize).ToList();

                var readingsToDelete = await context.SensorReadings
                    .Where(sr => batch.Contains(sr.Id))
                    .ToListAsync();

                context.SensorReadings.RemoveRange(readingsToDelete);
                await context.SaveChangesAsync();
                deletedCount += batch.Count;
            }

            _logger.LogInformation($"🗑️ Deleted {deletedCount} old readings in batches");
        }
    }
    }