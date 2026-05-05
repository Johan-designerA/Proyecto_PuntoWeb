namespace NorthWind.Sales.Validators.Entities.Users;

internal class UpdateUserDtoValidator : AbstractModelValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator(IValidationService<UpdateUserDto> validationService)
        : base(validationService)
    {
        AddRuleFor(u => u.FirstName)
            .NotEmpty("El nombre es obligatorio.")
            .MaximumLength(60, "El nombre no puede exceder 60 caracteres.");

        AddRuleFor(u => u.LastName)
            .NotEmpty("El apellido es obligatorio.")
            .MaximumLength(60, "El apellido no puede exceder 60 caracteres.");

        AddRuleFor(u => u.Email)
            .NotEmpty("El correo es obligatorio.")
            .EmailAddress("Debe ingresar un correo valido.")
            .MaximumLength(256, "El correo no puede exceder 256 caracteres.");

        AddRuleFor(u => u.Role)
            .NotEmpty("Debe seleccionar un rol.")
            .Must(BeValidRole, "El rol seleccionado no es valido.");
    }

    private static bool BeValidRole(string? role) =>
        role is "Empleado" or "Administrador" or "Cliente" or "Employee" or "Administrator";
}
