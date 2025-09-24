using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.ports;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.servicios
{
    internal class SearchMedicalRecord
    {
        private MedicalRecordPort medicalRecordPort;
        private object patientId;

        public SearchMedicalRecord(MedicalRecordPort port)
        {
            this.medicalRecordPort = port;
        }

        public MedicalRecordPort GetMedicalRecordPort()
        {
            return medicalRecordPort;
        }

        
        public MedicalRecord Find(string document, MedicalRecordPort medicalRecord)
        {
            MedicalRecord record = medicalRecordPort.FindById(patientId);

            if (record == null)
            {
                throw new Exception("Error: medical record not found");
            }

            return record;
        }
    }
}
