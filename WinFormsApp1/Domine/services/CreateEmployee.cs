using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.ports;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.servicios
{
    internal class CreateEmployee
    {
        private EmployeePort employeePort;

        public CreateEmployee(EmployeePort port)
        {
            this.employeePort = port;
        }

        public void Create(Employee employee)
        {
            employee.Role = "Employee";
            employee.DateCreated = DateTime.Now;

            if (employeePort.FindByDocument(employee.Document) != null)
            {
                throw new Exception("Error: Employee already exists, not saved");
            }

            employeePort.Save(employee);
        }
    }
}
