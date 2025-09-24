using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.servicios
{
    internal class CreatePatient
    {
        private PatientPort patientPort;

        public CreatePatient(PatientPort port)
        {
            this.patientPort = port;
        }

        public void Create(Patient patient)
        {
            patient.Role = "Paciente";
            patient.DateCreated = DateTime.Now;

            Patient existingPatient = patientPort.FindByDocument(patient);
            if (existingPatient != null)
            {
                throw new Exception("Error: Patient already exists, not saved");
            }

            patientPort.Save(patient);
        }
    }
}
