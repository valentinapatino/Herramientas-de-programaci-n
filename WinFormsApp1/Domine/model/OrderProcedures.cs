using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class OrderProcedures:Order
    {
        private long OrderNumber;
        private int ProcedureID;
        private long Amount;
        private long Frequency;
        private bool RequiresAssistance;
        private int SpecialistID;

        public long OrderNumber2 { get => OrderNumber; set => OrderNumber = value; }
        public int ProcedureID1 { get => ProcedureID; set => ProcedureID = value; }
        public long Amount1 { get => Amount; set => Amount = value; }
        public long Frequency1 { get => Frequency; set => Frequency = value; }
        public bool RequiresAssistance1 { get => RequiresAssistance; set => RequiresAssistance = value; }
        public int SpecialistID1 { get => SpecialistID; set => SpecialistID = value; }
    }
}
