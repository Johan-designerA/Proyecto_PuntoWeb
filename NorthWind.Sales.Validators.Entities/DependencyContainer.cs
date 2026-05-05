namespace Microsoft.Extensions.DependencyInjection;
public static class DependencyContainer
{
    public static IServiceCollection AddValidators(
    this IServiceCollection services)
    {
        services.AddModelValidator<CreateOrderDto,
        CreateOrderDtoValidator>();
        services.AddModelValidator<CreateOrderDetailDto,
        CreateOrderDetailDtoValidator>();
        services.AddModelValidator<SaveCustomerDto,
        SaveCustomerDtoValidator>();
        services.AddModelValidator<SaveProductDto,
        SaveProductDtoValidator>();
        services.AddModelValidator<CreateUserDto,
        CreateUserDtoValidator>();
        services.AddModelValidator<UpdateUserDto,
        UpdateUserDtoValidator>();
        return services;
    }
}
