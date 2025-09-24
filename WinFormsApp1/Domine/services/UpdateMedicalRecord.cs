using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.ports;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.servicios
{
    internal class UpdateMedicalRecord
    {
        private MedicalRecordPort medicalRecordPort;

        public UpdateMedicalRecord(MedicalRecordPort port)
        {
            this.medicalRecordPort = port;
        }

        public void Update(MedicalRecord record)
        {
            MedicalRecord existingRecord = medicalRecordPort.FindById(record);

            if (existingRecord == null)
            {
                throw new Exception("Error: Medical record not found, could not be updated");
            }

            existingRecord.Name = record.Name;
            existingRecord.Diagnosis = record.Diagnosis;
            existingRecord.Treatment = record.Treatment;
            existingRecord.Doctor1 = record.Doctor1;

            medicalRecordPort.Update(existingRecord);
        }
    }
}
