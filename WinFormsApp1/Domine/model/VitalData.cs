using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class VitalData:Visit
    {
        private long BloodPressure;
        private long Temperature;
        private long Pulse;
        private long OxygenLevel;

        public long BloodPressure1 { get => BloodPressure; set => BloodPressure = value; }
        public long Temperature1 { get => Temperature; set => Temperature = value; }
        public long Pulse1 { get => Pulse; set => Pulse = value; }
        public long OxygenLevel1 { get => OxygenLevel; set => OxygenLevel = value; }
    }
}
