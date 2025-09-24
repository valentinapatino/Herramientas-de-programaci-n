using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.servicios
{
    internal class UpdatePatient
    {
        private PatientPort patientPort;

        public UpdatePatient(PatientPort port)
        {
            this.patientPort = port;
        }

        public void Update(Patient patient)
        {
            Patient existingPatient = patientPort.FindByDocument(patient);

            if (existingPatient == null)
            {
                throw new Exception("Error: Patient not found, could not be updated");
            }

            existingPatient.Name = patient.Name;
            existingPatient.Address = patient.Address;
            existingPatient.Cellphone = patient.Cellphone;
            existingPatient.Email = patient.Email;
            existingPatient.Gender = patient.Gender;
            existingPatient.Contact = patient.Contact;

            patientPort.Update(existingPatient);
        }
    }
}

