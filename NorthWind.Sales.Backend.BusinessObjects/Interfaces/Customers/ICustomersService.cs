namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Customers;

public interface ICustomersService
{
    Task<PagedResultDto<CustomerDto>> GetPagedAsync(PagedRequestDto request);
    Task<CustomerDto?> GetByIdAsync(string customerId);
    Task<CustomerDto> CreateAsync(SaveCustomerDto customer);
    Task<CustomerDto> UpdateAsync(string customerId, SaveCustomerDto customer);
    Task DeleteAsync(string customerId);
}
