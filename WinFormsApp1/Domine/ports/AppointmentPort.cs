using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.ports
{
    internal interface AppointmentPort
    {
        object FindById(long appointmentId);
        bool PatientExists(string patientDocument);
        void Save(Appointment appointment);
    }
}
