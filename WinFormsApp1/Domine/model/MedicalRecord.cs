using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class MedicalRecord
    {
        private long medicalRecordId;
        private string document;
        private string name;
        private long recordId;
        private string patientId;
        private string diagnosis;
        private string treatment;
        private DateTime createdDate;
        private string Doctor;

        public long MedicalRecordId { get => medicalRecordId; set => medicalRecordId = value; }
        public string Document { get => document; set => document = value; }
        public string Name { get => name; set => name = value; }
        public long RecordId { get => recordId; set => recordId = value; }
        public string PatientId { get => patientId; set => patientId = value; }
        public string Diagnosis { get => diagnosis; set => diagnosis = value; }
        public string Treatment { get => treatment; set => treatment = value; }
        public DateTime CreatedDate { get => createdDate; set => createdDate = value; }
        public string Doctor1 { get => Doctor; set => Doctor = value; }
    }
