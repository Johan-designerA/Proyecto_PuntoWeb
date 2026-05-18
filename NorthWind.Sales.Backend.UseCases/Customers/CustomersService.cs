using NorthWind.Sales.Backend.UseCases.Common;
using System.Runtime.CompilerServices;

namespace NorthWind.Sales.Backend.UseCases.Customers;

internal class CustomersService(
    ICommandsRepository commandsRepository,
    IQueriesRepository queriesRepository,
    IModelValidatorHub<SaveCustomerDto> validator,
    IDomainLogger domainLogger,
    IUserService userService) : ICustomersService
{
    public async Task<PagedResultDto<CustomerDto>> GetPagedAsync(PagedRequestDto request)
    {
        GuardUser.AgainstUnauthenticated(userService);
        PagingValidationHelper.Validate(request);

        return await queriesRepository.GetCustomers(NormalizeRequest(request));
    }

    public async Task<CustomerDto?> GetByIdAsync(string customerId)
    {
        GuardUser.AgainstUnauthenticated(userService);
        return await queriesRepository.GetCustomer(NormalizeCustomerId(customerId));
    }

    public async Task<CustomerDto> CreateAsync(SaveCustomerDto customer)
    {
        GuardUser.AgainstUnauthenticated(userService);

        try
        {
            customer.Id = NormalizeCustomerId(customer.Id);
            customer.Name = customer.Name?.Trim() ?? string.Empty;
            customer.LastName = customer.LastName?.Trim() ?? string.Empty;

            await GuardModel.AgainstNotValid(validator, customer);

            if (await queriesRepository.GetCustomer(customer.Id) is not null)
            {
                throw new ValidationException([
                    new ValidationError(nameof(customer.Id), "Ya existe un cliente con ese codigo.")
                ]);
            }

            var created = await commandsRepository.CreateCustomer(customer);
            await LogSuccess("Cliente creado correctamente.", $"Crear Cliente: {created.Id}");
            return created;
        }
        catch (Exception ex)
        {
            await LogError("Error al crear cliente.", "Crear Cliente", ex);
            throw;
        }
    }

    public async Task<CustomerDto> UpdateAsync(string customerId, SaveCustomerDto customer)
    {
        GuardUser.AgainstUnauthenticated(userService);

        try
        {
            string normalizedId = NormalizeCustomerId(customerId);

            if (!string.IsNullOrWhiteSpace(customer.Id) &&
                NormalizeCustomerId(customer.Id) != normalizedId)
            {
                throw new ValidationException([
                    new ValidationError(nameof(customer.Id),
                        "El id enviado no coincide con el id de la ruta.")
                ]);
            }

            customer.Id = normalizedId;
            customer.Name = customer.Name?.Trim() ?? string.Empty;
            customer.LastName = customer.LastName?.Trim() ?? string.Empty;

            await GuardModel.AgainstNotValid(validator, customer);

            if (await queriesRepository.GetCustomer(normalizedId) is null)
            {
                throw new ValidationException([
                    new ValidationError(nameof(customer.Id), "El cliente no existe.")
                ]);
            }

            await commandsRepository.UpdateCustomer(normalizedId, customer);
            await LogSuccess("Cliente actualizado correctamente.", $"Actualizar Cliente: {normalizedId}");

            return await queriesRepository.GetCustomer(normalizedId) ?? new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                LastName = customer.LastName,
                CurrentBalance = customer.CurrentBalance,
                Estado = customer.Estado
            };
        }
        catch (Exception ex)
        {
            await LogError("Error al actualizar cliente.", $"Actualizar Cliente: {customerId}", ex);
            throw;
        }
    }

    public async Task DeleteAsync(string customerId)
    {
        GuardUser.AgainstUnauthenticated(userService);

        try
        {
            string normalizedId = NormalizeCustomerId(customerId);

            if (await queriesRepository.GetCustomer(normalizedId) is null)
            {
                throw new ValidationException([
                    new ValidationError(nameof(customerId), "El cliente no existe.")
                ]);
            }

            if (await queriesRepository.CustomerHasOrders(normalizedId))
            {
                throw new ValidationException([
                    new ValidationError(nameof(customerId),
                        "No se puede eliminar el cliente porque tiene ventas asociadas.")
                ]);
            }

            await commandsRepository.DeleteCustomer(normalizedId);
            await LogSuccess("Cliente eliminado correctamente.", $"Eliminar Cliente: {normalizedId}");
        }
        catch (Exception ex)
        {
            await LogError("Error al eliminar cliente.", $"Eliminar Cliente: {customerId}", ex);
            throw;
        }
    }

    private static string NormalizeCustomerId(string customerId) =>
        (customerId ?? string.Empty).Trim().ToUpperInvariant();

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
