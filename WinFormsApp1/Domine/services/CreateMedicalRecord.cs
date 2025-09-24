using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.ports;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.servicios
{
    internal class CreateMedicalRecord
    {
        private MedicalRecordPort recordPort;
        private PatientPort patientPort;

        public CreateMedicalRecord(MedicalRecordPort recordPort, PatientPort patientPort)
        {
            this.recordPort = recordPort;
            this.patientPort = patientPort;
        }
        public void Create(MedicalRecord record)
        {
            if (string.IsNullOrWhiteSpace(record.PatientId))
            {
                throw new Exception("Patient ID must be provided.");
            }

            var patient = patientPort.FindById(record.PatientId);
            if (patient == null)
            {
                throw new Exception("Error: patient does not exist, medical record cannot be created.");
            }

            record.CreatedDate = DateTime.Now;
            recordPort.Save(record);
        }
    }
}
