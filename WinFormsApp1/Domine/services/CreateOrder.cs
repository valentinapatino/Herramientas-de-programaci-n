using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.services
{
    internal class CreateOrder
    {
        private MedicalOrderPort medicalOrderPort;
        public CreateOrder(MedicalOrderPort port)
        {
            this.medicalOrderPort = port;
        }

        public void Create(MedicalOrder order)
        {
            bool exists = medicalOrderPort.PatientExists(order.PatientDocument1);

            if (!exists)
            {
                throw new Exception("Error: Patient not found, order cannot be created");
            }

            medicalOrderPort.CreateOrder(order);
        }
    }
}
