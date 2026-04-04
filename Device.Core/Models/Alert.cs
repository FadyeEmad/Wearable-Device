using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;

namespace Device.Core.Models
{
    public class Alert : BaseEntity
    {
        public int SensorId { get; set; }
        public double CurrentValue { get; set; }
        public string AlertType { get; set; }
        public DateTime CreatedAt { get; set; }

        public int PatientId { get; set; }
        public Patient patient { get; set; }
        public int SensorReadingId { get; set; }
        public SensorReading SensorReading { get; set; }
        public LogAlert? LogAlert { get; set; }
        public Sensor Sensor { get; set; }

    }
}
