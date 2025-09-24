using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Invoice
    {
        private long InvoiceNumber;
        private string PatientName;
        private string Service;
        private decimal Price;
        private DateTime CreatedDate;

        public long InvoiceNumber1 { get => InvoiceNumber; set => InvoiceNumber = value; }
        public string PatientName1 { get => PatientName; set => PatientName = value; }
        public string Service1 { get => Service; set => Service = value; }
        public decimal Price1 { get => Price; set => Price = value; }
        public DateTime CreatedDate1 { get => CreatedDate; set => CreatedDate = value; }
    }
}
