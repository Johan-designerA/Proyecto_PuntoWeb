//using NorthWind.Sales.Entities.Dtos.CreateOrder;
//using NorthWind.Sales.Entities.ValueObjects;
//using NorthWind.Sales.Frontend.BusinnessObjects.Interfaces;
//using System.Net.Http.Json;

using NorthWind.Sales.Entities.ValueObjects;

namespace NorthWind.Sales.Frontend.WebApiGateways;

internal class CreateOrderGateway(HttpClient client) : ICreateOrderGateway
{
    public async Task<int> CreateOrderAsync(CreateOrderDto order)
    {
        var Response = await client.PostAsJsonAsync(
        EndPoints.CreateOrder, order);
        return await Response.Content.ReadFromJsonAsync<int>();
    }
}
