using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Sales.Backend.BusinessObjects.POCOEntities
{
    public class OrderPostgres
    {
        public int Id { get; set; }
        public string Subtotal { get; set; }
        public string Totaldeliva { get; set; }
        public string TotalVenta { get; set; }
        public string Usuario { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
