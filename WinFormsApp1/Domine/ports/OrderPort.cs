using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.ports
{
    internal interface OrderPort
    {
        Order FindByPatient(string patientId);
    }
}
