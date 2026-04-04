using Device.Core.Models;
using Device.Repository.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Wearable_Device.Hubs;

namespace Wearable_Device.Services
{
    public class AlertService : IAlertService
    {
        private readonly DeviceDbcontext _context;
        private readonly ILogger<AlertService> _logger;
        private readonly IHubContext<SensorReadingHub> _hubContext;

        public AlertService(
            DeviceDbcontext context, 
            ILogger<AlertService> logger,
            IHubContext<SensorReadingHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _hubContext = hubContext;
        }

        public async Task CheckAndCreateAlert(SensorReading reading)
        {
            try
            {
                // Get sensor with its configuration
                var sensor = await _context.Sensors
                    .Include(s => s.SensorConfigs)
                    .Include(s => s.Device)
                    .FirstOrDefaultAsync(s => s.Id == reading.SensorId);

                if (sensor == null)
                {
                    _logger.LogWarning($"Sensor with ID {reading.SensorId} not found");
                    return;
                }

                // Get the active sensor configuration (assuming first config or you can add logic)
                var sensorConfig = sensor.SensorConfigs.FirstOrDefault();
                
                if (sensorConfig == null)
                {
                    _logger.LogWarning($"No configuration found for Sensor {reading.SensorId}");
                    return;
                }

                // Get Patient ID from Device
                int patientId = sensor.Device.PatientId;

                // Get Patient with Doctor info
                var patient = await _context.Patients
                    .Include(p => p.Doctor)
                    .Include(p => p.supervisors)
                    .FirstOrDefaultAsync(p => p.Id == patientId);

                if (patient == null)
                {
                    _logger.LogWarning($"Patient with ID {patientId} not found");
                    return;
                }

                // Check if reading is outside normal range
                bool isOutOfRange = reading.Value < sensorConfig.MinValue || reading.Value > sensorConfig.MaxValue;

                if (isOutOfRange)
                {
                    string alertType = reading.Value < sensorConfig.MinValue ? "LOW" : "HIGH";
                    
                    // Create Alert
                    var alert = new Alert
                    {
                        SensorId = reading.SensorId,
                        CurrentValue = reading.Value,
                        AlertType = alertType,
                        CreatedAt = DateTime.Now,
                        PatientId = patientId,
                        SensorReadingId = reading.Id
                    };

                    _context.Alerts.Add(alert);
                    await _context.SaveChangesAsync();

                    // Create LogAlert
                    var logAlert = new LogAlert
                    {
                        SensorId = reading.SensorId,
                        DeviceId = sensor.DeviceId,
                        ReadingValue = reading.Value,
                        MinNormal = sensorConfig.MinValue,
                        MaxNormal = sensorConfig.MaxValue,
                        AlertType = alertType,
                        CreatedAt = DateTime.Now,
                        PatientId = patientId,
                        AlertId = alert.Id
                    };

                    _context.LogAlerts.Add(logAlert);
                    await _context.SaveChangesAsync();

                    _logger.LogWarning($"🚨 ALERT Created! Sensor: {sensor.Name}, Value: {reading.Value}, Type: {alertType}");

                    // Send Alert notification via SignalR
                    var alertData = new
                    {
                        AlertId = alert.Id,
                        SensorId = reading.SensorId,
                        SensorName = sensor.Name,
                        CurrentValue = reading.Value,
                        AlertType = alertType,
                        MinNormal = sensorConfig.MinValue,
                        MaxNormal = sensorConfig.MaxValue,
                        CreatedAt = alert.CreatedAt,
                        PatientId = patientId,
                        PatientName = patient.Name
                    };

                    // Send to Patient
                    await _hubContext.Clients.Group($"Patient_{patientId}")
                        .SendAsync("ReceiveAlert", alertData);

                    // Send to Doctor
                    await _hubContext.Clients.Group($"Doctor_{patient.DoctorId}")
                        .SendAsync("ReceiveAlert", alertData);

                    // Send to all Supervisors of this patient
                    foreach (var supervisor in patient.supervisors)
                    {
                        await _hubContext.Clients.Group($"Supervisor_{supervisor.Id}")
                            .SendAsync("ReceiveAlert", alertData);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking and creating alert");
            }
        }
    }
}
