using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.servicios;

namespace WinFormsApp1.Domine.model
{
    internal class Employee : Person
    {
        private DateTime dateCreated;

        public DateTime DateCreated { get => dateCreated; set => dateCreated = value; }
    }


}
