using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Contact:Patient
    {
        private string name;
        private string PatientRelationship;
        private long EmergencyPhone;

        public string Name1 { get => name; set => name = value; }
        public string PatientRelationship1 { get => PatientRelationship; set => PatientRelationship = value; }
        public long EmergencyPhone1 { get => EmergencyPhone; set => EmergencyPhone = value; }
    }
}
