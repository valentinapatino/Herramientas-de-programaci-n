using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Order:Patient
    {
        private long OrderNumber;
        private long PatientDocument;
        private long DoctorDocument;
        private DateTime CreationDate;

        public long OrderNumber1 { get => OrderNumber; set => OrderNumber = value; }
        public long PatientDocument1 { get => PatientDocument; set => PatientDocument = value; }
        public long DoctorDocument1 { get => DoctorDocument; set => DoctorDocument = value; }
        public DateTime CreationDate1 { get => CreationDate; set => CreationDate = value; }
    }
}
