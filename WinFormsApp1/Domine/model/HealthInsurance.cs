using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class HealthInsurance:Patient
    {
        private string CompanyName;
        private long PolicyNumber;
        private string PolicyState;
        private long PolicyValidity;

        public string CompanyName1 { get => CompanyName; set => CompanyName = value; }
        public long PolicyNumber1 { get => PolicyNumber; set => PolicyNumber = value; }
        public string PolicyState1 { get => PolicyState; set => PolicyState = value; }
        public long PolicyValidity1 { get => PolicyValidity; set => PolicyValidity = value; }
    }
}
