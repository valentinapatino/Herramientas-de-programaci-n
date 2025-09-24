using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.servicios
{
    internal class CreateVisit
    {
        private VisitPort visitPort;
        public CreateVisit(VisitPort port)
        {
            this.visitPort = port;
        }

        public void Create(Visit visit)
        {
            if (!visitPort.PatientExists(visit.PatientDocument))
            {
                throw new Exception("Error: patient not found, visit not created");
            }

            if (visitPort.FindById(visit.VisitId) != null)
            {
                throw new Exception("Error: the visit already exists, it was not saved");
            }

            visitPort.Save(visit);
        }
    }
}
