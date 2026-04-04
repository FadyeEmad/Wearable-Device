using Device.Core.Models;

namespace Wearable_Device.Services
{
    public interface IAlertService
    {
        Task CheckAndCreateAlert(SensorReading reading);
    }
}
