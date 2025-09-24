using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.ports
{
    internal interface MedicalOrderPort
    {
        public void CreateOrder(MedicalOrder order);

        public bool PatientExists(long patientDocument1);
        
    }
}
