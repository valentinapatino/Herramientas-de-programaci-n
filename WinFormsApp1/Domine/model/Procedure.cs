using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Domine.model
{
    internal class Procedure:OrderProcedures
    {
        private long OrderNumber;

        public long OrderNumber3 { get => OrderNumber; set => OrderNumber = value; }
    }
}
