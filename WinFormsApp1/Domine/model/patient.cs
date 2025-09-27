using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Patient : Person
    {
        private string patientId;
        private string gender;
        private string contact;
        private DateTime dateCreated;

        public string PatientId { get => patientId; set => patientId = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Contact { get => contact; set => contact = value; }
        public DateTime DateCreated { get => dateCreated; set => dateCreated = value; }
    }

}
