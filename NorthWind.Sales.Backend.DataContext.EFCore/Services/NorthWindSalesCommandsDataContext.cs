
namespace NorthWind.Sales.Backend.DataContext.EFCore.Services;

// Esta clase implementa el Contexto de Datos lo que permite encapsular la 
// funcionalidad del contexto de datos de Entity Framework Core.
// Esto permitira remplazar Entity Framework Core por otro framework (Dapper, ADONET).
internal class NorthWindSalesCommandsDataContext(IOptions<DBOptions> dbOptions) :
    NorthWindSalesContext(dbOptions), INorthWindSalesCommandDataContext
{
    public async Task AddOrderAsync(Order order) => await AddAsync(order);    

    public  async Task AddOrderDetailsAsync(IEnumerable<OrderDetail> orderDetails) => 
        await AddRangeAsync(orderDetails);

    public async Task AddCustomerAsync(Customer customer) => await AddAsync(customer);

    public Task<Customer?> GetCustomerByIdAsync(string customerId) =>
        Customers.SingleOrDefaultAsync(c => c.Id == customerId);

    public void RemoveCustomer(Customer customer) => Customers.Remove(customer);

    public async Task AddProductAsync(Product product) => await AddAsync(product);

    public Task<Product?> GetProductByIdAsync(int productId) =>
        Products.SingleOrDefaultAsync(p => p.Id == productId);

    public void RemoveProduct(Product product) => Products.Remove(product);

    public async Task SaveChangesAsync() =>await GuardDBContext.AgainstSaveChangesErrorAsync(this);
}
