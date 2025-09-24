using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Billing:Patient
    {
        private string PatientName;
        private int age;
        private long PatientDocument;
        private string DoctorName;
        private string InsuranceCompanyName;
        private long PolicyNumber;
        private int DaysPolicyValidity;
        private DateTime PatientEndDate;

        public string PatientName1 { get => PatientName; set => PatientName = value; }
        public int Age { get => age; set => age = value; }
        public long PatientDocument1 { get => PatientDocument; set => PatientDocument = value; }
        public string DoctorName1 { get => DoctorName; set => DoctorName = value; }
        public string InsuranceCompanyName1 { get => InsuranceCompanyName; set => InsuranceCompanyName = value; }
        public long PolicyNumber1 { get => PolicyNumber; set => PolicyNumber = value; }
        public int DaysPolicyValidity1 { get => DaysPolicyValidity; set => DaysPolicyValidity = value; }
        public DateTime PatientEndDate1 { get => PatientEndDate; set => PatientEndDate = value; }
    }
}
