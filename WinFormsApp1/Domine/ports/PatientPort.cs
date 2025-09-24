using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.ports
{
    internal interface PatientPort
    {
        Patient FindByDocument(Patient patient);
        Patient FindById(string patientId);
        bool PatientExists(string patientDocument);
        void Save(Patient patient);
        void Update(Patient existingPatient);
    }
}
