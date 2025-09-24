using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;


namespace WinFormsApp1.Domine.servicios
{
    internal class CreateAppointment
    {
        private AppointmentPort appointmentPort;
        public CreateAppointment(AppointmentPort port)
        {
            this.appointmentPort = port;
        }

        public void Create(Appointment appointment)
        {
            if (!appointmentPort.PatientExists(appointment.PatientDocument))
            {
                throw new Exception("Error: patient not registered, appointment not created");
            }

            if (appointmentPort.FindById(appointment.AppointmentId) != null)
            {
                throw new Exception("Error: the appointment already exists, it was not saved");
            }

            appointment.Confirmed = true;
            appointmentPort.Save(appointment);
        }
    }
}
