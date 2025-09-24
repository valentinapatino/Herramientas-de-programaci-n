using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Appointment
    {
        private long appointmentId;
        private string patientDocument;
        private DateTime appointmentDate;
        private string service;
        private bool confirmed;

        public long AppointmentId { get => appointmentId; set => appointmentId = value; }
        public string PatientDocument { get => patientDocument; set => patientDocument = value; }
        public DateTime AppointmentDate { get => appointmentDate; set => appointmentDate = value; }
        public string Service { get => service; set => service = value; }
        public bool Confirmed { get => confirmed; set => confirmed = value; }
    }
}
