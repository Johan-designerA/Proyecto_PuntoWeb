namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Repositories;

public interface IQueriesRepository
{
    Task<decimal?> GetCustomerCurrentBalance(string customerId);
    Task<IEnumerable<ProductUnitsInStock>> GetProductsUnitsInStock(IEnumerable<int> productIds);
    Task<PagedResultDto<CustomerDto>> GetCustomers(PagedRequestDto request);
    Task<CustomerDto?> GetCustomer(string customerId);
    Task<bool> CustomerHasOrders(string customerId);
    Task<PagedResultDto<ProductDto>> GetProducts(PagedRequestDto request);
    Task<ProductDto?> GetProduct(int productId);
    Task<bool> ProductHasOrders(int productId);
    Task<PagedResultDto<SaleSummaryDto>> GetSales(PagedRequestDto request);
    Task<SaleDetailDto?> GetSale(int saleId, PagedRequestDto request);
    Task<IEnumerable<CountryDto>> GetCountries();
    Task<IEnumerable<CityDto>> GetCitiesByCountry(int countryId);
    Task<IEnumerable<PostalCodeDto>> GetPostalCodesByCity(int cityId);
}
