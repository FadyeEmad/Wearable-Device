using Microsoft.AspNetCore.SignalR;

namespace Wearable_Device.Hubs
{
    public class SensorReadingHub : Hub
    {
        /// <summary>
        /// Patient joins their own group to receive real-time updates
        /// </summary>
        public async Task JoinPatientGroup(int patientId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Patient_{patientId}");
            await Clients.Caller.SendAsync("Joined", $"Patient_{patientId}");
        }

        /// <summary>
        /// Doctor joins to monitor all their patients
        /// </summary>
        public async Task JoinDoctorGroup(int doctorId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Doctor_{doctorId}");
            await Clients.Caller.SendAsync("Joined", $"Doctor_{doctorId}");
        }

        /// <summary>
        /// Supervisor joins to monitor their patient
        /// </summary>
        public async Task JoinSupervisorGroup(int supervisorId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Supervisor_{supervisorId}");
            await Clients.Caller.SendAsync("Joined", $"Supervisor_{supervisorId}");
        }

        /// <summary>
        /// Leave a group
        /// </summary>
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("Left", groupName);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
