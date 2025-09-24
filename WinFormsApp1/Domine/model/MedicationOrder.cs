using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class MedicationOrder:Order
    {
        private long OrderNumber;
        private int MedicationID;
        private long Dose;
        private string TreatmentDuration;

        public long OrderNumber2 { get => OrderNumber; set => OrderNumber = value; }
        public int MedicationID1 { get => MedicationID; set => MedicationID = value; }
        public long Dose1 { get => Dose; set => Dose = value; }
        public string TreatmentDuration1 { get => TreatmentDuration; set => TreatmentDuration = value; }
    }
}
