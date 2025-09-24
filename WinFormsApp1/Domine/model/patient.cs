using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Patient
    {
        private long document;
        private string patientId;
        private string name;
        private DateTime Dateofbirth;
        private string gender;
        private string address;
        private long cellphone;
        private string email;
        private string contact;

        public long Document { get => document; set => document = value; }
        public string PatientId { get => patientId; set => patientId = value; }
        public string Name { get => name; set => name = value; }
        public DateTime Dateofbirth1 { get => Dateofbirth; set => Dateofbirth = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Address { get => address; set => address = value; }
        public long Cellphone { get => cellphone; set => cellphone = value; }
        public string Email { get => email; set => email = value; }
        public string Contact { get => contact; set => contact = value; }
        public string Role { get; internal set; }
        public DateTime DateCreated { get; internal set; }
    }
}
