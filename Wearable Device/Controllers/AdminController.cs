using Device.Core.Models;
using Device.Repository.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Wearable_Device.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly DeviceDbcontext _context;
        
        public AdminController(DeviceDbcontext context)
        {
            _context = context;
        }
        
        #region User Management
        
        /// <summary>
        /// Get all users pending approval
        /// </summary>
        [HttpGet("users/pending")]
        public async Task<IActionResult> GetPendingUsers()
        {
            var pendingUsers = await _context.Users
                .Where(u => !u.IsActive)
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.Role,
                    u.CreatedAt,
                    u.PatientId,
                    u.DoctorId,
                    u.SupervisorId,
                    PatientName = u.PatientId.HasValue ? u.Patient.Name : null,
                    DoctorName = u.DoctorId.HasValue ? u.Doctor.Name : null,
                    SupervisorName = u.SupervisorId.HasValue ? u.Supervisor.Name : null
                })
                .ToListAsync();
            
            return Ok(new 
            { 
                count = pendingUsers.Count,
                users = pendingUsers 
            });
        }
        
        /// <summary>
        /// Get all users with optional role filter
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers([FromQuery] string role = null)
        {
            var query = _context.Users.AsQueryable();
            
            if (!string.IsNullOrEmpty(role))
                query = query.Where(u => u.Role == role);
            
            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Email,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt,
                    u.LastLogin,
                    u.ApprovedAt,
                    u.PatientId,
                    u.DoctorId,
                    u.SupervisorId,
                    PatientName = u.PatientId.HasValue ? u.Patient.Name : null,
                    DoctorName = u.DoctorId.HasValue ? u.Doctor.Name : null,
                    SupervisorName = u.SupervisorId.HasValue ? u.Supervisor.Name : null
                })
                .ToListAsync();
            
            return Ok(new 
            { 
                count = users.Count,
                activeCount = users.Count(u => u.IsActive),
                inactiveCount = users.Count(u => !u.IsActive),
                users = users 
            });
        }
        
        /// <summary>
        /// Approve a pending user account
        /// </summary>
        [HttpPost("users/approve/{id}")]
        public async Task<IActionResult> ApproveUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            if (user.IsActive)
                return BadRequest(new { message = "User is already active" });
            
            user.IsActive = true;
            user.ApprovedAt = DateTime.UtcNow;
            user.ApprovedBy = GetCurrentUserId();
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = User.Identity.Name;
            
            await _context.SaveChangesAsync();
            
            return Ok(new 
            { 
                message = "User approved successfully", 
                user = new 
                { 
                    user.Id, 
                    user.Username, 
                    user.Email,
                    user.Role,
                    user.IsActive
                } 
            });
        }
        
        /// <summary>
        /// Reject and delete a pending user
        /// </summary>
        [HttpDelete("users/reject/{id}")]
        public async Task<IActionResult> RejectUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            if (user.IsActive)
                return BadRequest(new { message = "Cannot reject an active user. Use deactivate instead." });
            
            var username = user.Username;
            var email = user.Email;
            
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = $"User '{username}' ({email}) rejected and deleted successfully" });
        }
        
        /// <summary>
        /// Create a new user (auto-approved)
        /// </summary>
        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            // Validate email uniqueness
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new { message = "Email already exists" });
            
            // Validate role-specific IDs
            if (!ValidateRoleRequirements(request))
                return BadRequest(new { message = $"Invalid role configuration. {request.Role} role requires the corresponding ID." });
            
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                Role = request.Role,
                IsActive = true, // Admin-created users are auto-approved
                ApprovedAt = DateTime.UtcNow,
                ApprovedBy = GetCurrentUserId(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                SupervisorId = request.SupervisorId,
                CreatedBy = User.Identity.Name,
                CreatedAt = DateTime.UtcNow
            };
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            return Ok(new 
            { 
                message = "User created successfully", 
                userId = user.Id,
                user = new
                {
                    user.Id,
                    user.Username,
                    user.Email,
                    user.Role,
                    user.IsActive
                }
            });
        }
        
        /// <summary>
        /// Update user role
        /// </summary>
        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateRoleRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            // Prevent removing last admin
            if (user.Role == "Admin" && request.Role != "Admin")
            {
                var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
                if (adminCount <= 1)
                    return BadRequest(new { message = "Cannot change role of the last admin user" });
            }
            
            user.Role = request.Role;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = User.Identity.Name;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "User role updated successfully", newRole = user.Role });
        }
        
        /// <summary>
        /// Delete a user
        /// </summary>
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            // Prevent deleting last admin
            if (user.Role == "Admin")
            {
                var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
                if (adminCount <= 1)
                    return BadRequest(new { message = "Cannot delete the last admin user" });
            }
            
            var username = user.Username;
            
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = $"User '{username}' deleted successfully" });
        }
        
        /// <summary>
        /// Deactivate a user account
        /// </summary>
        [HttpPut("users/{id}/deactivate")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            if (!user.IsActive)
                return BadRequest(new { message = "User is already inactive" });
            
            // Prevent deactivating last admin
            if (user.Role == "Admin")
            {
                var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
                if (adminCount <= 1)
                    return BadRequest(new { message = "Cannot deactivate the last admin user" });
            }
            
            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = User.Identity.Name;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "User deactivated successfully" });
        }
        
        /// <summary>
        /// Activate a user account
        /// </summary>
        [HttpPut("users/{id}/activate")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            if (user.IsActive)
                return BadRequest(new { message = "User is already active" });
            
            user.IsActive = true;
            user.ApprovedAt = DateTime.UtcNow;
            user.ApprovedBy = GetCurrentUserId();
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = User.Identity.Name;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "User activated successfully" });
        }
        
        #endregion
        
        #region Sensor Management
        
        /// <summary>
        /// Get all sensors in the system
        /// </summary>
        [HttpGet("sensors")]
        public async Task<IActionResult> GetAllSensors()
        {
            var sensors = await _context.Sensors
                .Include(s => s.Device)
                    .ThenInclude(d => d.Patient)
                .Include(s => s.SensorConfigs)
                .OrderBy(s => s.DeviceId)
                    .ThenBy(s => s.Name)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Unit,
                    s.DeviceId,
                    DeviceSerial = s.Device.DeviceSerial,
                    PatientId = s.Device.PatientId,
                    PatientName = s.Device.Patient.Name,
                    Configuration = s.SensorConfigs.Select(sc => new
                    {
                        sc.MinValue,
                        sc.MaxValue
                    }).FirstOrDefault(),
                    LastReading = _context.SensorReadings
                        .Where(sr => sr.SensorId == s.Id)
                        .OrderByDescending(sr => sr.TimeStamp)
                        .Select(sr => new
                        {
                            sr.Value,
                            sr.TimeStamp
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();
            
            return Ok(new 
            { 
                count = sensors.Count,
                sensors = sensors 
            });
        }
        
        /// <summary>
        /// Create a new sensor
        /// </summary>
        [HttpPost("sensors")]
        public async Task<IActionResult> CreateSensor([FromBody] CreateSensorRequest request)
        {
            // Validate device exists
            var device = await _context.Device.FindAsync(request.DeviceId);
            if (device == null)
                return NotFound(new { message = "Device not found" });
            
            var sensor = new Sensor
            {
                Name = request.Name,
                Unit = request.Unit,
                DeviceId = request.DeviceId
            };
            
            _context.Sensors.Add(sensor);
            await _context.SaveChangesAsync();
            
            // Add sensor configuration if provided
            if (request.MinValue.HasValue && request.MaxValue.HasValue)
            {
                var config = new SensorConfig
                {
                    SensorId = sensor.Id,
                    MinValue = request.MinValue.Value,
                    MaxValue = request.MaxValue.Value
                };
                
                _context.SensorConfigs.Add(config);
                await _context.SaveChangesAsync();
            }
            
            return Ok(new 
            { 
                message = "Sensor created successfully", 
                sensorId = sensor.Id,
                sensor = new
                {
                    sensor.Id,
                    sensor.Name,
                    sensor.Unit,
                    sensor.DeviceId
                }
            });
        }
        
        /// <summary>
        /// Update sensor details
        /// </summary>
        [HttpPut("sensors/{id}")]
        public async Task<IActionResult> UpdateSensor(int id, [FromBody] UpdateSensorRequest request)
        {
            var sensor = await _context.Sensors
                .Include(s => s.SensorConfigs)
                .FirstOrDefaultAsync(s => s.Id == id);
            
            if (sensor == null)
                return NotFound(new { message = "Sensor not found" });
            
            sensor.Name = request.Name;
            sensor.Unit = request.Unit;
            
            // Update configuration if provided
            if (request.MinValue.HasValue && request.MaxValue.HasValue)
            {
                var config = sensor.SensorConfigs.FirstOrDefault();
                if (config != null)
                {
                    config.MinValue = request.MinValue.Value;
                    config.MaxValue = request.MaxValue.Value;
                }
                else
                {
                    var newConfig = new SensorConfig
                    {
                        SensorId = sensor.Id,
                        MinValue = request.MinValue.Value,
                        MaxValue = request.MaxValue.Value
                    };
                    _context.SensorConfigs.Add(newConfig);
                }
            }
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Sensor updated successfully" });
        }
        
        /// <summary>
        /// Delete a sensor
        /// </summary>
        [HttpDelete("sensors/{id}")]
        public async Task<IActionResult> DeleteSensor(int id)
        {
            var sensor = await _context.Sensors.FindAsync(id);
            
            if (sensor == null)
                return NotFound(new { message = "Sensor not found" });
            
            var sensorName = sensor.Name;
            
            _context.Sensors.Remove(sensor);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = $"Sensor '{sensorName}' deleted successfully" });
        }
        
        #endregion
        
        #region System Statistics
        
        /// <summary>
        /// Get comprehensive system statistics
        /// </summary>
        [HttpGet("stats")]
        public async Task<IActionResult> GetSystemStats()
        {
            var stats = new
            {
                Users = new
                {
                    Total = await _context.Users.CountAsync(),
                    Active = await _context.Users.CountAsync(u => u.IsActive),
                    Pending = await _context.Users.CountAsync(u => !u.IsActive),
                    ByRole = new
                    {
                        Admins = await _context.Users.CountAsync(u => u.Role == "Admin"),
                        Doctors = await _context.Users.CountAsync(u => u.Role == "Doctor"),
                        Patients = await _context.Users.CountAsync(u => u.Role == "Patient"),
                        Supervisors = await _context.Users.CountAsync(u => u.Role == "Supervisor")
                    }
                },
                Medical = new
                {
                    TotalPatients = await _context.Patients.CountAsync(),
                    TotalDoctors = await _context.Doctor.CountAsync(),
                    TotalSupervisors = await _context.Supervisor.CountAsync()
                },
                Devices = new
                {
                    TotalDevices = await _context.Device.CountAsync(),
                    TotalSensors = await _context.Sensors.CountAsync(),
                    ActiveDevices = await _context.Device
                        .CountAsync(d => _context.SensorReadings
                            .Any(sr => sr.Sensor.DeviceId == d.Id && sr.TimeStamp >= DateTime.UtcNow.AddHours(-24)))
                },
                Readings = new
                {
                    TotalReadings = await _context.SensorReadings.CountAsync(),
                    Today = await _context.SensorReadings
                        .CountAsync(sr => sr.TimeStamp.Date == DateTime.Today),
                    ThisWeek = await _context.SensorReadings
                        .CountAsync(sr => sr.TimeStamp >= DateTime.Today.AddDays(-7)),
                    LastHour = await _context.SensorReadings
                        .CountAsync(sr => sr.TimeStamp >= DateTime.UtcNow.AddHours(-1))
                },
                Alerts = new
                {
                    TotalAlerts = await _context.Alerts.CountAsync(),
                    Today = await _context.Alerts
                        .CountAsync(a => a.CreatedAt.Date == DateTime.Today),
                    ThisWeek = await _context.Alerts
                        .CountAsync(a => a.CreatedAt >= DateTime.Today.AddDays(-7)),
                    HighAlerts = await _context.Alerts
                        .CountAsync(a => a.AlertType == "HIGH" && a.CreatedAt.Date == DateTime.Today),
                    LowAlerts = await _context.Alerts
                        .CountAsync(a => a.AlertType == "LOW" && a.CreatedAt.Date == DateTime.Today)
                }
            };
            
            return Ok(stats);
        }
        
        /// <summary>
        /// Get recent system activity
        /// </summary>
        [HttpGet("activity")]
        public async Task<IActionResult> GetRecentActivity([FromQuery] int limit = 50)
        {
            var recentLogins = await _context.Users
                .Where(u => u.LastLogin != null)
                .OrderByDescending(u => u.LastLogin)
                .Take(limit)
                .Select(u => new
                {
                    Type = "Login",
                    u.Username,
                    u.Role,
                    Timestamp = u.LastLogin,
                    Details = $"{u.Username} ({u.Role}) logged in"
                })
                .ToListAsync();
            
            var recentAlerts = await _context.Alerts
                .Include(a => a.patient)
                .Include(a => a.Sensor)
                .OrderByDescending(a => a.CreatedAt)
                .Take(limit)
                .Select(a => new
                {
                    Type = "Alert",
                    Username = a.patient.Name,
                    Role = "Patient",
                    Timestamp = (DateTime?)a.CreatedAt,
                    Details = $"{a.Sensor.Name}: {a.CurrentValue} ({a.AlertType})"
                })
                .ToListAsync();
            
            var recentUsers = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Take(limit)
                .Select(u => new
                {
                    Type = "UserCreated",
                    u.Username,
                    u.Role,
                    Timestamp = (DateTime?)u.CreatedAt,
                    Details = $"New {u.Role} user registered: {u.Username}"
                })
                .ToListAsync();
            
            var allActivity = recentLogins
                .Concat(recentAlerts)
                .Concat(recentUsers)
                .OrderByDescending(a => a.Timestamp)
                .Take(limit)
                .ToList();
            
            return Ok(new 
            { 
                count = allActivity.Count,
                activity = allActivity 
            });
        }
        
        /// <summary>
        /// Get critical alerts requiring attention
        /// </summary>
        [HttpGet("critical-alerts")]
        public async Task<IActionResult> GetCriticalAlerts([FromQuery] int hours = 24)
        {
            var cutoffTime = DateTime.UtcNow.AddHours(-hours);
            
            var criticalAlerts = await _context.Alerts
                .Include(a => a.patient)
                .Include(a => a.SensorId)
                .Where(a => a.CreatedAt >= cutoffTime)
                .GroupBy(a => a.PatientId)
                .Select(g => new
                {
                    PatientId = g.Key,
                    PatientName = g.First().patient.Name,
                    AlertCount = g.Count(),
                    LatestAlert = g.OrderByDescending(a => a.CreatedAt).First(),
                    AlertTypes = g.GroupBy(a => a.AlertType)
                        .Select(t => new { Type = t.Key, Count = t.Count() })
                        .ToList()
                })
                .OrderByDescending(x => x.AlertCount)
                .ToListAsync();
            
            return Ok(new 
            { 
                timeRange = $"Last {hours} hours",
                patientsWithAlerts = criticalAlerts.Count,
                totalAlerts = criticalAlerts.Sum(x => x.AlertCount),
                patients = criticalAlerts
            });
        }
        
        #endregion
        
        #region Helper Methods
        
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim);
        }
        
        private bool ValidateRoleRequirements(CreateUserRequest request)
        {
            return request.Role switch
            {
                "Patient" => request.PatientId.HasValue,
                "Doctor" => request.DoctorId.HasValue,
                "Supervisor" => request.SupervisorId.HasValue,
                "Admin" => true,
                _ => false
            };
        }
        
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
        
        #endregion
    }
    
    #region Request Models
    
    public class CreateUserRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
        public int? SupervisorId { get; set; }
    }
    
    public class UpdateRoleRequest
    {
        public string Role { get; set; }
    }
    
    public class CreateSensorRequest
    {
        public string Name { get; set; }
        public string Unit { get; set; }
        public int DeviceId { get; set; }
        public double? MinValue { get; set; }
        public double? MaxValue { get; set; }
    }
    
    public class UpdateSensorRequest
    {
        public string Name { get; set; }
        public string Unit { get; set; }
        public double? MinValue { get; set; }
        public double? MaxValue { get; set; }
    }
    
    #endregion
}
