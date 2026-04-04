using Device.Core.Models;
using Device.Repository.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using System.Text;
using System.Text.Json;
using Wearable_Device.DTOs;
using Wearable_Device.Hubs;
using Wearable_Device.Services;

public class MqttSubscriberService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MqttSubscriberService> _logger;
    private IMqttClient _client;

    public MqttSubscriberService(
        IServiceScopeFactory scopeFactory,
        ILogger<MqttSubscriberService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new MqttFactory();
        _client = factory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("YOUR_UBUNTU_SERVER_IP", 1883)
            .Build();

        // when connect 
        _client.ConnectedAsync += e =>
        {
            _logger.LogInformation("✅ Connected To MQTT Broker Successfully");
            return Task.CompletedTask;
        };

        // when disconnect
        _client.DisconnectedAsync += e =>
        {
            _logger.LogWarning("❌ Disconnected From MQTT Broker");
            return Task.CompletedTask;
        };

        //  receive message
        _client.ApplicationMessageReceivedAsync += async e =>
        {
            var message = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

            _logger.LogInformation($"📩 Message Received: {message}");

            try
            {
                var dto = JsonSerializer.Deserialize<SensorReadingDto>(message);

                if (dto == null)
                {
                    _logger.LogWarning("⚠ Received message but deserialization failed");
                    return;
                }

                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<DeviceDbcontext>();
                var alertService = scope.ServiceProvider.GetRequiredService<IAlertService>();
                var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<SensorReadingHub>>();

                // Create and save sensor reading
                var entity = new SensorReading
                {
                    SensorId = dto.sensor_id,
                    Value = dto.reading,
                    TimeStamp = dto.time
                };

                context.SensorReadings.Add(entity);
                await context.SaveChangesAsync();

                _logger.LogInformation("Saved To Database Successfully");

                // Get sensor info with device and patient
                var sensor = await context.Sensors
                    .Include(s => s.Device)
                        .ThenInclude(d => d.Patient)
                            .ThenInclude(p => p.Doctor)
                    .Include(s => s.Device)
                        .ThenInclude(d => d.Patient)
                            .ThenInclude(p => p.supervisors)
                    .FirstOrDefaultAsync(s => s.Id == dto.sensor_id);

                if (sensor != null && sensor.Device != null && sensor.Device.Patient != null)
                {
                    var patient = sensor.Device.Patient;
                    
                    // Prepare reading data for SignalR
                    var readingData = new
                    {
                        Id = entity.Id,
                        SensorId = sensor.Id,
                        SensorName = sensor.Name,
                        Unit = sensor.Unit,
                        Value = entity.Value,
                        TimeStamp = entity.TimeStamp,
                        PatientId = patient.Id,
                        PatientName = patient.Name
                    };

                    // Send to Patient
                    await hubContext.Clients.Group($"Patient_{patient.Id}")
                        .SendAsync("ReceiveReading", readingData);

                    // Send to Doctor
                    await hubContext.Clients.Group($"Doctor_{patient.DoctorId}")
                        .SendAsync("ReceiveReading", readingData);

                    // Send to all Supervisors
                    foreach (var supervisor in patient.supervisors)
                    {
                        await hubContext.Clients.Group($"Supervisor_{supervisor.Id}")
                            .SendAsync("ReceiveReading", readingData);
                    }

                    _logger.LogInformation($"📡 Sent real-time update to Patient {patient.Id}, Doctor {patient.DoctorId}");
                }

                // Check and create alert if needed
                await alertService.CheckAndCreateAlert(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔥 Error While Processing MQTT Message");
            }
        };

        try
        {
            _logger.LogInformation("⏳ Trying To Connect To MQTT Broker...");
            await _client.ConnectAsync(options, stoppingToken);

            await _client.SubscribeAsync("sensors/#");

            _logger.LogInformation("📡 Subscribed To sensors/#");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "🚨 Failed To Connect To MQTT Broker");
        }

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
