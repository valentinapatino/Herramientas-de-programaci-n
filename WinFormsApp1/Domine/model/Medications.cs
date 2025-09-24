using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Medications:MedicationOrder
    {
        private long MedicationOrder;

        public long MedicationOrder1 { get => MedicationOrder; set => MedicationOrder = value; }
    }
}
