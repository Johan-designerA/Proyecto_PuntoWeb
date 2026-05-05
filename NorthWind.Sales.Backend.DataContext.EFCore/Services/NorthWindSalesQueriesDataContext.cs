
namespace NorthWind.Sales.Backend.DataContext.EFCore.Services;

internal class NorthWindSalesQueriesDataContext :
NorthWindSalesContext,
INorthWindSalesQueriesDataContext
{
    public NorthWindSalesQueriesDataContext(IOptions<DBOptions> dbOptions)
    : base(dbOptions)
    {
        ChangeTracker.QueryTrackingBehavior =
        QueryTrackingBehavior.NoTracking;
    }
    public new IQueryable<Order> Orders => base.Orders;
    public new IQueryable<Repositories.Entities.OrderDetail> OrderDetails => base.OrderDetails;
    public new IQueryable<Customer> Customers => base.Customers;
    public new IQueryable<Product> Products => base.Products;
    public new IQueryable<Country> Countries => base.Countries;
    public new IQueryable<City> Cities => base.Cities;
    public new IQueryable<PostalCode> PostalCodes => base.PostalCodes;
    public Task<int> CountAsync<ReturnType>(IQueryable<ReturnType> queryable) =>
        queryable.CountAsync();
    public Task<bool> AnyAsync<ReturnType>(IQueryable<ReturnType> queryable) =>
        queryable.AnyAsync();
    public Task<ReturnType> FirstOrDefaultAync<ReturnType>(
    IQueryable<ReturnType> queryable) =>
    queryable.FirstOrDefaultAsync();
    public Task<ReturnType?> SingleOrDefaultAsync<ReturnType>(
        IQueryable<ReturnType> queryable) =>
        queryable.SingleOrDefaultAsync();
    public async Task<IEnumerable<ReturnType>> ToListAsync<ReturnType>(
        IQueryable<ReturnType> queryable) =>
        await queryable.ToListAsync();
    public Task<decimal> SumAsync(IQueryable<decimal> queryable) =>
        queryable.SumAsync();
    public Task<int> SumAsync(IQueryable<int> queryable) =>
        queryable.SumAsync();
}
