namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Products;

public interface IProductsService
{
    Task<PagedResultDto<ProductDto>> GetPagedAsync(PagedRequestDto request);
    Task<ProductDto?> GetByIdAsync(int productId);
    Task<ProductDto> CreateAsync(SaveProductDto product);
    Task<ProductDto> UpdateAsync(int productId, SaveProductDto product);
    Task DeleteAsync(int productId);
}
