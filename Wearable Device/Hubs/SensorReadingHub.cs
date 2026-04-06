using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Wearable_Device.Hubs
{
    // ? «·‹ Hub „Õ„Ì »‹ JWT - ·«“„ ÌﬂÊ‰ ⁄‰œﬂ valid token ⁄‘«‰   ’·
    [Authorize]
    public class SensorReadingHub : Hub
    {
        /// <summary>
        /// «·„—Ì÷ ÌœŒ· ⁄·Ï Group » «⁄ Â ⁄‘«‰ Ì‘Ê› ﬁ—«¡« Â.
        /// »‰ √ﬂœ ≈‰ «·‹ PatientId ›Ì «·‹ Token ÂÊ ‰›” «··Ì »Ìÿ·»Â°
        /// ⁄‘«‰ „—Ì÷ „«Ì‘Ê›‘ »Ì«‰«  „—Ì÷  «‰Ì.
        /// </summary>
        public async Task JoinPatientGroup(int patientId)
        {
            var userRole = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userPatientId = Context.User?.FindFirst("PatientId")?.Value;

            // Admin Ìﬁœ— ÌœŒ· √Ì Group
            bool isAdmin = userRole == "Admin";
            // «·„—Ì÷ ÌœŒ· Group » «⁄ Â »”
            bool isOwner = userRole == "Patient" && userPatientId == patientId.ToString();

            if (!isAdmin && !isOwner)
            {
                await Clients.Caller.SendAsync("Error", "Unauthorized: You can only join your own group.");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Patient_{patientId}");
            await Clients.Caller.SendAsync("Joined", $"Patient_{patientId}");
        }

        /// <summary>
        /// «·ÿ»Ì» ÌœŒ· ⁄·Ï Group » «⁄ Â ⁄‘«‰ Ì‘Ê› ﬁ—«¡«  „—÷«Â.
        /// »‰ √ﬂœ ≈‰ «·‹ DoctorId ›Ì «·‹ Token ÂÊ ‰›” «··Ì »Ìÿ·»Â.
        /// </summary>
        public async Task JoinDoctorGroup(int doctorId)
        {
            var userRole = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userDoctorId = Context.User?.FindFirst("DoctorId")?.Value;

            bool isAdmin = userRole == "Admin";
            bool isOwner = userRole == "Doctor" && userDoctorId == doctorId.ToString();

            if (!isAdmin && !isOwner)
            {
                await Clients.Caller.SendAsync("Error", "Unauthorized: You can only join your own group.");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Doctor_{doctorId}");
            await Clients.Caller.SendAsync("Joined", $"Doctor_{doctorId}");
        }

        /// <summary>
        /// «·„‘—› ÌœŒ· ⁄·Ï Group » «⁄ Â ⁄‘«‰ Ì‘Ê› ﬁ—«¡«  «·„—Ì÷ «·„”ƒÊ· ⁄‰Â.
        /// »‰ √ﬂœ ≈‰ «·‹ SupervisorId ›Ì «·‹ Token ÂÊ ‰›” «··Ì »Ìÿ·»Â.
        /// </summary>
        public async Task JoinSupervisorGroup(int supervisorId)
        {
            var userRole = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userSupervisorId = Context.User?.FindFirst("SupervisorId")?.Value;

            bool isAdmin = userRole == "Admin";
            bool isOwner = userRole == "Supervisor" && userSupervisorId == supervisorId.ToString();

            if (!isAdmin && !isOwner)
            {
                await Clients.Caller.SendAsync("Error", "Unauthorized: You can only join your own group.");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Supervisor_{supervisorId}");
            await Clients.Caller.SendAsync("Joined", $"Supervisor_{supervisorId}");
        }

        /// <summary>
        /// „€«œ—… Group „⁄Ì‰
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