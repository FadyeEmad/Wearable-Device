using Device.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Device.Repository.Data.Configurations
{
    internal class LogAlertConfigations : IEntityTypeConfiguration<LogAlert>
    {
        public void Configure(EntityTypeBuilder<LogAlert> builder)
        {
            builder.HasOne(la => la.Patient)
            .WithMany(p => p.logAlerts)
            .HasForeignKey(p => p.PatientId)
            .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
