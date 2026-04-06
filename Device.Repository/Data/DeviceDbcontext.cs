using Device.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Device.Repository.Data
{
    public class DeviceDbcontext : DbContext
    {
        public DeviceDbcontext(DbContextOptions<DeviceDbcontext> options) : base (options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<SensorReading> SensorReadings { get; set; }
        public DbSet<SensorConfig> SensorConfigs { get; set; }
        public DbSet<Sensor> Sensors { get; set; }
        
        public DbSet<WearableDevice> WearableDevice { get; set; }

        public DbSet<Doctor> Doctor { get; set; }

        public DbSet<Alert> Alerts { get; set; }
        public DbSet<LogAlert> LogAlerts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Supervisor> Supervisor { get; set; }




    }
}
