using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.ports;
using WinFormsApp1.Domine.model;


namespace WinFormsApp1.Domine.servicios
{
    internal class CreateInvoice
    {
            private InvoicePort invoicePort;
            public CreateInvoice(InvoicePort port)
            {
                this.invoicePort = port;
            }
            public void Create(Invoice invoice)
            {
                invoice.CreatedDate1 = DateTime.Now;

                if (invoicePort.FindByNumber(invoice.InvoiceNumber1) != null)
                {
                    throw new Exception("Error: the invoice already exists, it was not saved");
                }

                invoicePort.Save(invoice);
            }

    }
}
