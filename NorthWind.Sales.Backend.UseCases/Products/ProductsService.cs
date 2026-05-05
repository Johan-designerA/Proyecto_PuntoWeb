using NorthWind.Sales.Backend.UseCases.Common;

namespace NorthWind.Sales.Backend.UseCases.Products;

internal class ProductsService(
    ICommandsRepository commandsRepository,
    IQueriesRepository queriesRepository,
    IModelValidatorHub<SaveProductDto> validator,
    IUserService userService) : IProductsService
{
    public async Task<PagedResultDto<ProductDto>> GetPagedAsync(PagedRequestDto request)
    {
        GuardUser.AgainstUnauthenticated(userService);
        PagingValidationHelper.Validate(request);
        return await queriesRepository.GetProducts(NormalizeRequest(request));
    }

    public async Task<ProductDto?> GetByIdAsync(int productId)
    {
        GuardUser.AgainstUnauthenticated(userService);
        return await queriesRepository.GetProduct(productId);
    }

    public async Task<ProductDto> CreateAsync(SaveProductDto product)
    {
        GuardUser.AgainstUnauthenticated(userService);
        product.Name = product.Name?.Trim() ?? string.Empty;

        await GuardModel.AgainstNotValid(validator, product);

        return await commandsRepository.CreateProduct(product);
    }

    public async Task<ProductDto> UpdateAsync(int productId, SaveProductDto product)
    {
        GuardUser.AgainstUnauthenticated(userService);
        product.Name = product.Name?.Trim() ?? string.Empty;

        await GuardModel.AgainstNotValid(validator, product);

        if (await queriesRepository.GetProduct(productId) is null)
        {
            throw new ValidationException([
                new ValidationError(nameof(productId), "El producto no existe.")
            ]);
        }

        await commandsRepository.UpdateProduct(productId, product);

        return await queriesRepository.GetProduct(productId) ?? new ProductDto
        {
            Id = productId,
            Name = product.Name,
            UnitsInStock = product.UnitsInStock,
            UnitPrice = product.UnitPrice,
            Estado = product.Estado,
            Iva = product.Iva,
            Imagen = product.Imagen
        };
    }

    public async Task DeleteAsync(int productId)
    {
        GuardUser.AgainstUnauthenticated(userService);

        if (await queriesRepository.GetProduct(productId) is null)
        {
            throw new ValidationException([
                new ValidationError(nameof(productId), "El producto no existe.")
            ]);
        }

        if (await queriesRepository.ProductHasOrders(productId))
        {
            throw new ValidationException([
                new ValidationError(nameof(productId),
                    "No se puede eliminar el producto porque tiene ventas asociadas.")
            ]);
        }

        await commandsRepository.DeleteProduct(productId);
    }

    private static PagedRequestDto NormalizeRequest(PagedRequestDto request) =>
     new()
     {
         PageNumber = request.PageNumber,
         PageSize = request.PageSize,
         Search = request.Search?.Trim(),
         Field = request.Field?.Trim().ToLower() // 🔥 ESTO FALTABA
     };
}
