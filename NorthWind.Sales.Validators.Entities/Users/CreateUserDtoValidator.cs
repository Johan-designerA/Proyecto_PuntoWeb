namespace NorthWind.Sales.Validators.Entities.Users;

internal class CreateUserDtoValidator : AbstractModelValidator<CreateUserDto>
{
    public CreateUserDtoValidator(IValidationService<CreateUserDto> validationService)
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

        AddRuleFor(u => u.Password)
            .StopOnFirstFailure()
            .NotEmpty("La contrasena es obligatoria.")
            .MinimumLength(6, "La contrasena debe tener al menos 6 caracteres.")
            .Must(password => password.Any(char.IsLower), "La contrasena debe incluir una letra minuscula.")
            .Must(password => password.Any(char.IsUpper), "La contrasena debe incluir una letra mayuscula.")
            .Must(password => password.Any(char.IsDigit), "La contrasena debe incluir un numero.")
            .Must(password => password.Any(character => !char.IsLetterOrDigit(character)),
                "La contrasena debe incluir un caracter especial.");
    }

    private static bool BeValidRole(string? role) =>
        role is "Empleado" or "Administrador" or "Cliente" or "Employee" or "Administrator";
}
