using NorthWind.Sales.Backend.UseCases.Common;

namespace NorthWind.Sales.Backend.UseCases.Users;

internal class UsersService(
    IUsersRepository usersRepository,
    IModelValidatorHub<CreateUserDto> createValidator,
    IModelValidatorHub<UpdateUserDto> updateValidator,
    IUserService userService) : IUsersService
{
    public async Task<UserDto?> GetCurrentAsync()
    {
        GuardUser.AgainstUnauthenticated(userService);
        return await usersRepository.GetUserByEmail(userService.UserName);
    }

    public async Task<PagedResultDto<UserDto>> GetPagedAsync(PagedRequestDto request)
    {
        GuardUser.AgainstUnauthenticated(userService);
        await EnsureAdministratorAsync();
        PagingValidationHelper.Validate(request);

        return await usersRepository.GetUsers(NormalizeRequest(request));
    }

    public async Task<UserDto?> GetByIdAsync(string userId)
    {
        GuardUser.AgainstUnauthenticated(userService);
        await EnsureAdministratorAsync();

        return await usersRepository.GetUser(NormalizeId(userId));
    }

    public async Task<UserDto> CreateAsync(CreateUserDto user)
    {
        GuardUser.AgainstUnauthenticated(userService);
        await EnsureAdministratorAsync();

        Normalize(user);
        await GuardModel.AgainstNotValid(createValidator, user);

        if (await usersRepository.GetUserByEmail(user.Email) is not null)
        {
            throw new ValidationException([
                new ValidationError(nameof(user.Email), "Ya existe un usuario con ese correo.")
            ]);
        }

        return await usersRepository.CreateUser(user);
    }

    public async Task<UserDto> UpdateAsync(string userId, UpdateUserDto user)
    {
        GuardUser.AgainstUnauthenticated(userService);
        await EnsureAdministratorAsync();

        string normalizedId = NormalizeId(userId);

        Normalize(user);
        await GuardModel.AgainstNotValid(updateValidator, user);
        ValidatePasswordIfProvided(user.Password);

        var existingUser = await usersRepository.GetUser(normalizedId)
            ?? throw new ValidationException([
                new ValidationError(nameof(userId), "El usuario no existe.")
            ]);

        var userWithSameEmail = await usersRepository.GetUserByEmail(user.Email);
        if (userWithSameEmail is not null && userWithSameEmail.Id != normalizedId)
        {
            throw new ValidationException([
                new ValidationError(nameof(user.Email), "Ya existe un usuario con ese correo.")
            ]);
        }

        if (IsAdministrator(existingUser.Role) &&
            !IsAdministrator(user.Role) &&
            await usersRepository.IsLastAdministrator(normalizedId))
        {
            throw new ValidationException([
                new ValidationError(nameof(user.Role), "Debe existir al menos un administrador en el sistema.")
            ]);
        }

        return await usersRepository.UpdateUser(normalizedId, user);
    }

    public async Task<UserDto> UpdateCurrentProfilePhotoAsync(UpdateProfilePhotoDto profilePhoto)
    {
        GuardUser.AgainstUnauthenticated(userService);

        var currentUser = await usersRepository.GetUserByEmail(userService.UserName)
            ?? throw new ValidationException([
                new ValidationError(nameof(userService.UserName), "El usuario no existe.")
            ]);

        return await usersRepository.UpdateProfilePhoto(currentUser.Id, profilePhoto.FotoPerfil);
    }

    public async Task DeleteAsync(string userId)
    {
        GuardUser.AgainstUnauthenticated(userService);
        await EnsureAdministratorAsync();

        string normalizedId = NormalizeId(userId);

        if (await usersRepository.GetUser(normalizedId) is null)
        {
            throw new ValidationException([
                new ValidationError(nameof(userId), "El usuario no existe.")
            ]);
        }

        if (await usersRepository.IsLastAdministrator(normalizedId))
        {
            throw new ValidationException([
                new ValidationError(nameof(userId), "No se puede eliminar el ultimo administrador del sistema.")
            ]);
        }

        await usersRepository.DeleteUser(normalizedId);
    }

    // =========================
    // NORMALIZACIÓN
    // =========================

    private static string NormalizeId(string userId) =>
        (userId ?? string.Empty).Trim();

    private static PagedRequestDto NormalizeRequest(PagedRequestDto request) =>
        new()
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            Field = request.Field?.Trim().ToLowerInvariant(),
            Value = request.Value?.Trim().ToUpperInvariant()
        };

    private static void Normalize(CreateUserDto user)
    {
        user.Email = user.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        user.FirstName = user.FirstName?.Trim() ?? string.Empty;
        user.LastName = user.LastName?.Trim() ?? string.Empty;
        user.Role = NormalizeRole(user.Role);
    }

    private static void Normalize(UpdateUserDto user)
    {
        user.Email = user.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        user.FirstName = user.FirstName?.Trim() ?? string.Empty;
        user.LastName = user.LastName?.Trim() ?? string.Empty;
        user.Role = NormalizeRole(user.Role);
        user.Password = string.IsNullOrWhiteSpace(user.Password)
            ? null
            : user.Password.Trim();
    }

    private static string NormalizeRole(string? role) =>
        IsAdministrator(role)
            ? "Administrador"
            : string.Equals(role, "Cliente", StringComparison.OrdinalIgnoreCase)
                ? "Cliente"
                : "Empleado";

    // =========================
    // VALIDACIÓN PASSWORD
    // =========================

    private static void ValidatePasswordIfProvided(string? password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return;

        List<ValidationError> errors = [];

        if (password.Length < 6)
            errors.Add(new ValidationError(nameof(UpdateUserDto.Password),
                "La contrasena debe tener al menos 6 caracteres."));

        if (!password.Any(char.IsLower))
            errors.Add(new ValidationError(nameof(UpdateUserDto.Password),
                "La contrasena debe incluir una letra minuscula."));

        if (!password.Any(char.IsUpper))
            errors.Add(new ValidationError(nameof(UpdateUserDto.Password),
                "La contrasena debe incluir una letra mayuscula."));

        if (!password.Any(char.IsDigit))
            errors.Add(new ValidationError(nameof(UpdateUserDto.Password),
                "La contrasena debe incluir un numero."));

        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            errors.Add(new ValidationError(nameof(UpdateUserDto.Password),
                "La contrasena debe incluir un caracter especial."));

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    // =========================
    // SEGURIDAD
    // =========================

    private async Task EnsureAdministratorAsync()
    {
        var currentUser = await usersRepository.GetUserByEmail(userService.UserName);

        if (currentUser is null || !IsAdministrator(currentUser.Role))
        {
            throw new UnauthorizedAccessException(
                "Solo los administradores pueden gestionar usuarios.");
        }
    }

    private static bool IsAdministrator(string? role) =>
        string.Equals(role, "Administrador", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase);
}
