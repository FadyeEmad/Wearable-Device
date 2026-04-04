using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;

namespace Device.Core.Models
{
    public class LogAlert : BaseEntity
    {
        public int SensorId { get; set; }
        public int DeviceId { get; set; }
        public double ReadingValue { get; set; }
        public double MinNormal { get; set; }
        public double MaxNormal { get; set; }
        public string AlertType { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int AlertId { get; set; }
        public Alert Alert { get; set; }

        

    }
}
