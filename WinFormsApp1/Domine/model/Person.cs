using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Person
    {
        private long document;
        private string name;
        private string email;
        private long cellphone;
        private DateTime dateofbirth;
        private string address;
        private string role;
        private string username;
        private string password;

        public Person () { }

        public long Document { get => document; set => document = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public long Cellphone { get => cellphone; set => cellphone = value; }
        public DateTime Dateofbirth { get => dateofbirth; set => dateofbirth = value; }
        public string Address { get => address; set => address = value; }
        public string Role { get => role; set => role = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
    }
}
