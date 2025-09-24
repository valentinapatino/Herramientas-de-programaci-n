using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Visit:Patient
    {
        private long visitId;
        private string patientDocument;
        private string medications;
        private string procedure;
        private long order;
        private string visitData;
        private string observations;

        public long VisitId { get => visitId; set => visitId = value; }
        public string PatientDocument { get => patientDocument; set => patientDocument = value; }
        public string Medications { get => medications; set => medications = value; }
        public string Procedure { get => procedure; set => procedure = value; }
        public long Order { get => order; set => order = value; }
        public string VisitData { get => visitData; set => visitData = value; }
        public string Observations { get => observations; set => observations = value; }
    }
}
