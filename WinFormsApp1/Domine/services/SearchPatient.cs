using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.servicios
{
    internal class SearchPatient
    {
        private PatientPort patientPort;
        public SearchPatient(PatientPort port)
        {
            this.patientPort = port;
        }
        public Patient Search(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
            {
                throw new Exception("Patient ID must be provided.");
            }

            Patient patient = patientPort.FindById(patientId);

            if (patient == null)
            {
                throw new Exception("Patient not found in the system.");
            }

            return patient;
        }
    }
}
