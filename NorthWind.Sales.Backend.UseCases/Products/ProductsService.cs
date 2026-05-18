using NorthWind.Sales.Backend.UseCases.Common;
using System.Runtime.CompilerServices;

namespace NorthWind.Sales.Backend.UseCases.Products;

internal class ProductsService(
    ICommandsRepository commandsRepository,
    IQueriesRepository queriesRepository,
    IModelValidatorHub<SaveProductDto> validator,
    IDomainLogger domainLogger,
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

        try
        {
            product.Name = product.Name?.Trim() ?? string.Empty;

            await GuardModel.AgainstNotValid(validator, product);

            var created = await commandsRepository.CreateProduct(product);
            await LogSuccess("Producto creado correctamente.", $"Crear Producto: {created.Id}");
            return created;
        }
        catch (Exception ex)
        {
            await LogError("Error al crear producto.", "Crear Producto", ex);
            throw;
        }
    }

    public async Task<ProductDto> UpdateAsync(int productId, SaveProductDto product)
    {
        GuardUser.AgainstUnauthenticated(userService);

        try
        {
            product.Name = product.Name?.Trim() ?? string.Empty;

            await GuardModel.AgainstNotValid(validator, product);

            if (await queriesRepository.GetProduct(productId) is null)
            {
                throw new ValidationException([
                    new ValidationError(nameof(productId), "El producto no existe.")
                ]);
            }

            await commandsRepository.UpdateProduct(productId, product);
            await LogSuccess("Producto actualizado correctamente.", $"Actualizar Producto: {productId}");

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
        catch (Exception ex)
        {
            await LogError("Error al actualizar producto.", $"Actualizar Producto: {productId}", ex);
            throw;
        }
    }

    public async Task DeleteAsync(int productId)
    {
        GuardUser.AgainstUnauthenticated(userService);

        try
        {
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
            await LogSuccess("Producto eliminado correctamente.", $"Eliminar Producto: {productId}");
        }
        catch (Exception ex)
        {
            await LogError("Error al eliminar producto.", $"Eliminar Producto: {productId}", ex);
            throw;
        }
    }

    private static PagedRequestDto NormalizeRequest(PagedRequestDto request) =>
        new()
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            Search = request.Search?.Trim(),
            Field = request.Field?.Trim().ToLower()
        };

    private Task LogSuccess(
        string information,
        string accion,
        [CallerMemberName] string metodo = "",
        [CallerFilePath] string rutaArchivo = "",
        [CallerLineNumber] int linea = 0) =>
        domainLogger.LogInformation(new DomainLog(
            information,
            CurrentUserName(),
            accion,
            metodo: metodo,
            rutaArchivo: rutaArchivo,
            linea: linea));

    private Task LogError(
        string information,
        string accion,
        Exception exception,
        [CallerMemberName] string metodo = "",
        [CallerFilePath] string rutaArchivo = "",
        [CallerLineNumber] int linea = 0) =>
        domainLogger.LogInformation(new DomainLog(
            information,
            CurrentUserName(),
            accion,
            exception.Message,
            metodo,
            rutaArchivo,
            linea));

    private string CurrentUserName() =>
        string.IsNullOrWhiteSpace(userService.UserName) ? "Desconocido" : userService.UserName;
}
