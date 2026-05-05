using NorthWind.Sales.Entities.Dtos.CreateOrder.postgresql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.CreateOrder.postgresql
{
    public interface ICreateOrderInputPortPostgresql
    {

        Task Handle(CreateOrderDtoPostgres orderDto);
    }
}
