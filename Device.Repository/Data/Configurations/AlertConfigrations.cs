using Device.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Device.Repository.Data.Configurations
{
    internal class AlertConfigrations : IEntityTypeConfiguration<Alert>
    {
        public void Configure(EntityTypeBuilder<Alert> builder)
        {
            builder.HasOne(a => a.SensorReading)
            .WithOne(sr => sr.Alert)
            .HasForeignKey<Alert>(a => a.SensorReadingId)
            .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
