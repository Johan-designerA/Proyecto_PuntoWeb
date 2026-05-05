using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Sales.Entities.Dtos.CreateOrder.postgresql
{
   
        public class CreateOrderDtoPostgres(double subtotal, int totaldeliva, double totalventa,
    string usuario )
        {
            public double Subtotal => subtotal;
            public int Totaldeliva => totaldeliva;
            public double TotalVenta => totalventa;
            public string Usuario => usuario;
        }
    
}
