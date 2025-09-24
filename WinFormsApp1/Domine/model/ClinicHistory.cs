using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class ClinicHistory:Patient
    {
        private DateTime Date;
        private long DoctorDocument;
        private string ReasonConsultation;
        private string symptomatology;
        private string diagnosis;

        public DateTime Date1 { get => Date; set => Date = value; }
        public long DoctorDocument1 { get => DoctorDocument; set => DoctorDocument = value; }
        public string ReasonConsultation1 { get => ReasonConsultation; set => ReasonConsultation = value; }
        public string Symptomatology { get => symptomatology; set => symptomatology = value; }
        public string Diagnosis { get => diagnosis; set => diagnosis = value; }
    }
}
