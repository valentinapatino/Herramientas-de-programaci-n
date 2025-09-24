using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class MedicalOrder
    {
        private long OrderId;
        private long PatientDocument;
        private string Description;
        private DateTime Date;

        public long OrderId1 { get => OrderId; set => OrderId = value; }
        public long PatientDocument1 { get => PatientDocument; set => PatientDocument = value; }
        public string Description1 { get => Description; set => Description = value; }
        public DateTime Date1 { get => Date; set => Date = value; }
    }
}
