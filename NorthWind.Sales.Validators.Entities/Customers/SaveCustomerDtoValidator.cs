namespace NorthWind.Sales.Validators.Entities.Customers;

internal class SaveCustomerDtoValidator : AbstractModelValidator<SaveCustomerDto>
{
    public SaveCustomerDtoValidator(IValidationService<SaveCustomerDto> validationService)
        : base(validationService)
    {
        AddRuleFor(c => c.Id)
            .NotEmpty("El código del cliente es obligatorio.")
            .Length(5, "El código del cliente debe tener exactamente 5 caracteres.");

        AddRuleFor(c => c.Name)
            .NotEmpty("El nombre del cliente es obligatorio.")
            .MaximumLength(40, "El nombre del cliente no puede exceder 40 caracteres.");
        AddRuleFor(c => c.LastName)
            .NotEmpty("El apellido del cliente es obligatorio.")
            .MaximumLength(40, "El apellido del cliente no puede exceder 40 caracteres.");

       
        AddRuleFor(c => c.CurrentBalance)
            .Must(value => value >= 0m, "El saldo actual no puede ser negativo.");
    }
}
