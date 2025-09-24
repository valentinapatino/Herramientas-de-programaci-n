using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class OrderHelp:Order
    {
        private long OrderNumber;
        private int DiagnosticHelpID;
        private long Amount;
        private bool RequiresAssistance;
        private int SpecialistTypeID;

        public long OrderNumber2 { get => OrderNumber; set => OrderNumber = value; }
        public int DiagnosticHelpID1 { get => DiagnosticHelpID; set => DiagnosticHelpID = value; }
        public long Amount1 { get => Amount; set => Amount = value; }
        public bool RequiresAssistance1 { get => RequiresAssistance; set => RequiresAssistance = value; }
        public int SpecialistTypeID1 { get => SpecialistTypeID; set => SpecialistTypeID = value; }
    }
}
