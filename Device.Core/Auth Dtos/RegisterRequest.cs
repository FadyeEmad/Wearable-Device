using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Device.Core.Auth_Dtos
{
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Patient", "Doctor", "Supervisor", "Admin"

        // Role specific IDs (optional based on role)
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
        public int? SupervisorId { get; set; }
    }
}
