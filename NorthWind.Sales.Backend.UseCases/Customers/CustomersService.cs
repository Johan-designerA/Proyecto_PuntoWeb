using NorthWind.Sales.Backend.UseCases.Common;

namespace NorthWind.Sales.Backend.UseCases.Customers;

internal class CustomersService(
    ICommandsRepository commandsRepository,
    IQueriesRepository queriesRepository,
    IModelValidatorHub<SaveCustomerDto> validator,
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

        customer.Id = NormalizeCustomerId(customer.Id);
        customer.Name = customer.Name?.Trim() ?? string.Empty;

        // 👇 NUEVO: normalizar apellido
        customer.LastName = customer.LastName?.Trim() ?? string.Empty;

        await GuardModel.AgainstNotValid(validator, customer);

        if (await queriesRepository.GetCustomer(customer.Id) is not null)
        {
            throw new ValidationException([
                new ValidationError(nameof(customer.Id), "Ya existe un cliente con ese código.")
            ]);
        }

        return await commandsRepository.CreateCustomer(customer);
    }

    public async Task<CustomerDto> UpdateAsync(string customerId, SaveCustomerDto customer)
    {
        GuardUser.AgainstUnauthenticated(userService);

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

        // 👇 NORMALIZAR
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

        return await queriesRepository.GetCustomer(normalizedId) ?? new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            LastName = customer.LastName, // 👈 IMPORTANTE
            CurrentBalance = customer.CurrentBalance,
            Estado = customer.Estado
        };
    }

    public async Task DeleteAsync(string customerId)
    {
        GuardUser.AgainstUnauthenticated(userService);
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
}
