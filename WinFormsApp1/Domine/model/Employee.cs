using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.servicios;

namespace WinFormsApp1.Domine.model
{
    internal class Employee
    {
        private long document;
        private string name;
        private string role;
        private DateTime dateCreated;

        public long Document { get => document; set => document = value; }
        public string Name { get => name; set => name = value; }
        public string Role { get => role; set => role = value; }
        public DateTime DateCreated { get => dateCreated; set => dateCreated = value; }
    }

}
