using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;

namespace Device.Core.Models
{
    public class SensorConfig : BaseEntity
    {
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
        public int ConfigurationProfileId { get; set; }
        public ConfigurationProfile ConfigurationProfile { get; set; }
        public int SensorId { get; set; }
        public Sensor Sensor { get; set; }

    }
}
