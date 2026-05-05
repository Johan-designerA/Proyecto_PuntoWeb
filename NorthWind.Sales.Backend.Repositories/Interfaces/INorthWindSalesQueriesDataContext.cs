

namespace NorthWind.Sales.Backend.Repositories.Interfaces;

public interface INorthWindSalesQueriesDataContext
{
    IQueryable<Order> Orders { get; }
    IQueryable<Entities.OrderDetail> OrderDetails { get; }
    IQueryable<Customer> Customers { get; }
    IQueryable<Product> Products { get; }
    IQueryable<Country> Countries { get; }
    IQueryable<City> Cities { get; }
    IQueryable<PostalCode> PostalCodes { get; }
    Task<int> CountAsync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<bool> AnyAsync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<ReturnType> FirstOrDefaultAync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<ReturnType?> SingleOrDefaultAsync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<IEnumerable<ReturnType>> ToListAsync<ReturnType>(IQueryable<ReturnType> queryable);
    Task<decimal> SumAsync(IQueryable<decimal> queryable);
    Task<int> SumAsync(IQueryable<int> queryable);
}
