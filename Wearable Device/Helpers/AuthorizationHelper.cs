using System.Security.Claims;
using Device.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace Wearable_Device.Helpers
{
    public static class AuthorizationHelper
    {
        public static int GetCurrentUserId(ClaimsPrincipal user)
        {
            return int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        }

        // ✅ async Task<bool>
        public static async Task<bool> CanAccessPatient(ClaimsPrincipal user, int patientId, DeviceDbcontext context)
        {
            var role = user.FindFirst(ClaimTypes.Role)?.Value;
            if (role == "Admin") return true;
            if (role == "Patient")
                return user.FindFirst("PatientId")?.Value == patientId.ToString();
            if (role == "Doctor")
            {
                var userDoctorId = user.FindFirst("DoctorId")?.Value;
                if (string.IsNullOrEmpty(userDoctorId)) return false;
                var patient = await context.Patients.FindAsync(patientId);
                return patient?.DoctorId.ToString() == userDoctorId;
            }
            return false;
        }

        // ✅ async Task<bool>
        public static async Task<bool> CanAccessDoctor(ClaimsPrincipal user, int doctorId)
        {
            var role = user.FindFirst(ClaimTypes.Role)?.Value;
            if (role == "Admin") return true;
            if (role == "Doctor")
                return user.FindFirst("DoctorId")?.Value == doctorId.ToString();
            return await Task.FromResult(false);
        }

        // ✅ async Task<bool>
        public static async Task<bool> CanAccessSupervisor(ClaimsPrincipal user, int supervisorId)
        {
            var role = user.FindFirst(ClaimTypes.Role)?.Value;
            if (role == "Admin") return true;
            if (role == "Supervisor")
                return user.FindFirst("SupervisorId")?.Value == supervisorId.ToString();
            return await Task.FromResult(false);
        }

        public static bool ValidateRoleRequirements(string role, int? patientId, int? doctorId, int? supervisorId)
        {
            return role switch
            {
                "Patient" => patientId.HasValue,
                "Doctor" => doctorId.HasValue,
                "Supervisor" => supervisorId.HasValue,
                "Admin" => true,
                _ => false
            };
        }
    }
}