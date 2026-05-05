namespace NorthWind.Sales.Validators.Entities.Products;

internal class SaveProductDtoValidator : AbstractModelValidator<SaveProductDto>
{
    public SaveProductDtoValidator(IValidationService<SaveProductDto> validationService)
        : base(validationService)
    {
        AddRuleFor(p => p.Name)
            .NotEmpty("El nombre del producto es obligatorio.")
            .MaximumLength(40, "El nombre del producto no puede exceder 40 caracteres.");

        AddRuleFor<int>(p => p.UnitsInStock)
            .Must(value => value >= 0, "Las unidades en stock no pueden ser negativas.");

        AddRuleFor(p => p.UnitPrice)
            .GreaterThan<decimal>(0, "El precio unitario debe ser mayor que cero.");

        AddRuleFor(p => p.Iva)
            .Must(value => value >= 0m, "El IVA no puede ser negativo.");
    }
}
