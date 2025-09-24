using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.ports;
using WinFormsApp1.Domine.model;

namespace WinFormsApp1.Domine.servicios
{
    internal class UpdateEmployee
    {
        private EmployeePort employeePort;
        public UpdateEmployee(EmployeePort port)
        {
            this.employeePort = port;
        }

        public void Update(Employee employee)
        {
            Employee existingEmployee = employeePort.FindByDocument(employee.Document);

            if (existingEmployee == null)
            {
                throw new Exception("Error: Employee not found, cannot be updated");
            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Role = employee.Role;

            employeePort.Update(existingEmployee); 
        }
    }
}
