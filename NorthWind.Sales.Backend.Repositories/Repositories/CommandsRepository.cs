using NorthWind.Sales.Backend.BusinessObjects.Aggregates;
using NorthWind.Sales.Backend.BusinessObjects.Interfaces.Repositories;
using NorthWind.Sales.Backend.Repositories.Interfaces;

namespace NorthWind.Sales.Backend.Repositories.Repositories;

internal class CommandsRepository(INorthWindSalesCommandDataContext context) : ICommandsRepository
{
    // Agregar/Crear la orden al repositorio usando el Contexto de Datos
    public async Task CreateOrder(OrderAggregate order)
    {
        // agregar el encabezado
        await context.AddOrderAsync(order);

        // agregar el detalle (LINQ)
        await context.AddOrderDetailsAsync(
            order.OrderDetails
            .Select(d => new Entities.OrderDetail
            {               
                Order = order,
                ProductId = d.ProductId,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice 
            }).ToArray()); 
    }

    public async Task<CustomerDto> CreateCustomer(SaveCustomerDto customer)
    {
        Customer entity = new()
        {
            Id = customer.Id,
            Name = customer.Name,
            LastName= customer.LastName,
            CurrentBalance = customer.CurrentBalance
        };

        await context.AddCustomerAsync(entity);
        await context.SaveChangesAsync();

        return new CustomerDto
        {
            Id = entity.Id,
            Name = entity.Name,
            LastName=entity.LastName,
            CurrentBalance = entity.CurrentBalance
        };
    }

    public async Task<bool> UpdateCustomer(string customerId, SaveCustomerDto customer)
    {
        Customer? entity = await context.GetCustomerByIdAsync(customerId);
        if (entity is null)
        {
            return false;
        }

        entity.Name = customer.Name;
        entity.LastName = customer.LastName;
        entity.CurrentBalance = customer.CurrentBalance;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCustomer(string customerId)
    {
        Customer? entity = await context.GetCustomerByIdAsync(customerId);
        if (entity is null)
        {
            return false;
        }

        context.RemoveCustomer(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<ProductDto> CreateProduct(SaveProductDto product)
    {
        Product entity = new()
        {
            Name = product.Name,
            UnitsInStock = product.UnitsInStock,
            UnitPrice = product.UnitPrice
        };

        await context.AddProductAsync(entity);
        await context.SaveChangesAsync();

        return new ProductDto
        {
            Id = entity.Id,
            Name = entity.Name,
            UnitsInStock = entity.UnitsInStock,
            UnitPrice = entity.UnitPrice
        };
    }

    public async Task<bool> UpdateProduct(int productId, SaveProductDto product)
    {
        Product? entity = await context.GetProductByIdAsync(productId);
        if (entity is null)
        {
            return false;
        }

        entity.Name = product.Name;
        entity.UnitsInStock = product.UnitsInStock;
        entity.UnitPrice = product.UnitPrice;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProduct(int productId)
    {
        Product? entity = await context.GetProductByIdAsync(productId);
        if (entity is null)
        {
            return false;
        }

        context.RemoveProduct(entity);
        await context.SaveChangesAsync();
        return true;
    }

    // Realizar la persistencia usando el Contenxto de Datos
    public async Task SaveChanges() => await context.SaveChangesAsync();    
}

