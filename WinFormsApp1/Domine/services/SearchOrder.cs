using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.servicios
{
    internal class SearchOrder
    {
        private OrderPort orderPort;
        public SearchOrder(OrderPort port)
        {
            this.orderPort = port;
        }

        public Order Search(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
            {
                throw new Exception("Patient ID must be provided");
            }

            Order order = orderPort.FindByPatient(patientId);

            if (order == null)
            {
                throw new Exception("No records found for this patient");
            }

            return order;
        }
    }
}
