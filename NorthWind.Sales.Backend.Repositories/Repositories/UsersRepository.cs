using NorthWind.Exceptions.Entities.Exceptions;
using NorthWind.Validation.Entities.ValueObjects;

namespace NorthWind.Sales.Backend.Repositories.Repositories;

internal class UsersRepository(
    IMembershipUsersDbContext context,
    IPasswordHasher<MembershipUser> passwordHasher) : IUsersRepository
{
    public async Task<PagedResultDto<UserDto>> GetUsers(PagedRequestDto request)
    {
        string field = request.Field?.Trim().ToLowerInvariant() ?? string.Empty;
        string value = request.Value?.Trim().ToUpperInvariant() ?? string.Empty;

        var query =
            from user in context.Users.AsNoTracking()
            join userRole in context.UserRoles.AsNoTracking()
                on user.Id equals userRole.UserId into userRoleGroup
            from userRole in userRoleGroup.DefaultIfEmpty()
            join role in context.Roles.AsNoTracking()
                on userRole.RoleId equals role.Id into roleGroup
            from role in roleGroup.DefaultIfEmpty()

            select new { user, role };

        // ============================
        // FILTRO POR CAMPO
        // ============================
        if (!string.IsNullOrWhiteSpace(field) && !string.IsNullOrWhiteSpace(value))
        {
            query = query.Where(x =>
                field == "firstname" ? (x.user.FirstName ?? "").ToUpper().StartsWith(value) :
                field == "lastname" ? (x.user.LastName ?? "").ToUpper().StartsWith(value) :
                field == "email" ? (x.user.Email ?? "").ToUpper().StartsWith(value) :
                field == "role" ? (x.role != null && x.role.Name != null &&
                                         x.role.Name.ToUpper().StartsWith(value)) :
                field == "status" ? (
                    (x.user.EmailConfirmed && "ACTIVO".StartsWith(value)) ||
                    (!x.user.EmailConfirmed && "BLOQUEADO".StartsWith(value))
                )
                : true
            );
        }

        var finalQuery =
            from x in query
            orderby x.user.Email
            select new UserDto
            {
                Id = x.user.Id,
                Email = x.user.Email ?? string.Empty,
                FirstName = x.user.FirstName ?? string.Empty,
                LastName = x.user.LastName ?? string.Empty,
                FotoPerfil = EncodeFotoPerfil(x.user.FotoPerfil),
                Role = MembershipRoles.Normalize(
                    x.role != null ? x.role.Name : MembershipRoles.Employee
                ),
                EmailConfirmed = x.user.EmailConfirmed
            };

        int totalCount = await finalQuery.CountAsync();

        List<UserDto> items = await finalQuery
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PagedResultDto<UserDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }





    public async Task<UserDto?> GetUser(string userId)
    {
        return await (
            from user in context.Users.AsNoTracking()
            join userRole in context.UserRoles.AsNoTracking() on user.Id equals userRole.UserId into userRoleGroup
            from userRole in userRoleGroup.DefaultIfEmpty()
            join role in context.Roles.AsNoTracking() on userRole.RoleId equals role.Id into roleGroup
            from role in roleGroup.DefaultIfEmpty()
            where user.Id == userId
            select new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                FotoPerfil = EncodeFotoPerfil(user.FotoPerfil),
                Role = MembershipRoles.Normalize(role != null ? role.Name : MembershipRoles.Employee),
                EmailConfirmed = user.EmailConfirmed
            }).SingleOrDefaultAsync();
    }

    public async Task<UserDto?> GetUserByEmail(string email)
    {
        string normalizedEmail = NormalizeEmail(email);
        return await (
            from user in context.Users.AsNoTracking()
            join userRole in context.UserRoles.AsNoTracking() on user.Id equals userRole.UserId into userRoleGroup
            from userRole in userRoleGroup.DefaultIfEmpty()
            join role in context.Roles.AsNoTracking() on userRole.RoleId equals role.Id into roleGroup
            from role in roleGroup.DefaultIfEmpty()
            where user.NormalizedEmail == normalizedEmail
            select new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                FotoPerfil = EncodeFotoPerfil(user.FotoPerfil),
                Role = MembershipRoles.Normalize(role != null ? role.Name : MembershipRoles.Employee),
                EmailConfirmed = user.EmailConfirmed
            }).SingleOrDefaultAsync();
    }

    public async Task<UserDto> CreateUser(CreateUserDto user)
    {
        await EnsureRolesExistAsync();

        var entity = new MembershipUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = user.Email,
            NormalizedUserName = NormalizeEmail(user.Email),
            Email = user.Email,
            NormalizedEmail = NormalizeEmail(user.Email),
            FirstName = user.FirstName,
            LastName = user.LastName,
            FotoPerfil = DecodeFotoPerfil(user.FotoPerfil),
            EmailConfirmed = user.EmailConfirmed,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };
        entity.PasswordHash = passwordHasher.HashPassword(entity, user.Password);

        context.Users.Add(entity);
        await context.SaveChangesAsync();

        await SetRoleAsync(entity.Id, user.Role);
        return await GetUser(entity.Id) ?? throw UserNotFound();
    }

    public async Task<UserDto> UpdateUser(string userId, UpdateUserDto user)
    {
        var entity = await context.Users.SingleOrDefaultAsync(current => current.Id == userId)
            ?? throw UserNotFound();

        entity.Email = user.Email;
        entity.NormalizedEmail = NormalizeEmail(user.Email);
        entity.UserName = user.Email;
        entity.NormalizedUserName = NormalizeEmail(user.Email);
        entity.FirstName = user.FirstName;
        entity.LastName = user.LastName;
        if (user.FotoPerfil is not null)
        {
            entity.FotoPerfil = DecodeFotoPerfil(user.FotoPerfil);
        }
        entity.EmailConfirmed = user.EmailConfirmed;
        entity.ConcurrencyStamp = Guid.NewGuid().ToString();

        if (!string.IsNullOrWhiteSpace(user.Password))
        {
            entity.PasswordHash = passwordHasher.HashPassword(entity, user.Password);
            entity.SecurityStamp = Guid.NewGuid().ToString();
        }

        await context.SaveChangesAsync();
        await SetRoleAsync(entity.Id, user.Role);
        return await GetUser(entity.Id) ?? throw UserNotFound();
    }

    public async Task<UserDto> UpdateProfilePhoto(string userId, string? fotoPerfil)
    {
        var entity = await context.Users.SingleOrDefaultAsync(current => current.Id == userId)
            ?? throw UserNotFound();

        entity.FotoPerfil = DecodeFotoPerfil(fotoPerfil);
        entity.ConcurrencyStamp = Guid.NewGuid().ToString();

        await context.SaveChangesAsync();
        return await GetUser(entity.Id) ?? throw UserNotFound();
    }

    public async Task DeleteUser(string userId)
    {
        var entity = await context.Users.SingleOrDefaultAsync(current => current.Id == userId)
            ?? throw UserNotFound();

        var userRoles = await context.UserRoles.Where(item => item.UserId == userId).ToListAsync();
        if (userRoles.Count > 0)
        {
            context.UserRoles.RemoveRange(userRoles);
        }

        context.Users.Remove(entity);
        await context.SaveChangesAsync();
    }

    public async Task<bool> IsLastAdministrator(string userId)
    {
        string? administratorRoleId = await context.Roles
            .Where(role => role.Name == MembershipRoles.Administrator)
            .Select(role => role.Id)
            .SingleOrDefaultAsync();

        if (administratorRoleId is null)
        {
            return false;
        }

        int administratorCount = await context.UserRoles.CountAsync(item => item.RoleId == administratorRoleId);
        bool currentIsAdministrator = await context.UserRoles.AnyAsync(item =>
            item.UserId == userId && item.RoleId == administratorRoleId);

        return currentIsAdministrator && administratorCount == 1;
    }

    private async Task EnsureRolesExistAsync()
    {
        if (!await context.Roles.AnyAsync(role => role.Name == MembershipRoles.Employee))
        {
            context.Roles.Add(new IdentityRole
            {
                Name = MembershipRoles.Employee,
                NormalizedName = MembershipRoles.Employee.ToUpperInvariant()
            });
        }

        if (!await context.Roles.AnyAsync(role => role.Name == MembershipRoles.Administrator))
        {
            context.Roles.Add(new IdentityRole
            {
                Name = MembershipRoles.Administrator,
                NormalizedName = MembershipRoles.Administrator.ToUpperInvariant()
            });
        }

        if (!await context.Roles.AnyAsync(role => role.Name == MembershipRoles.Cliente))
        {
            context.Roles.Add(new IdentityRole
            {
                Name = MembershipRoles.Cliente,
                NormalizedName = MembershipRoles.Cliente.ToUpperInvariant()
            });
        }

        await context.SaveChangesAsync();
    }

    private async Task SetRoleAsync(string userId, string roleName)
    {
        await EnsureRolesExistAsync();

        var existingUserRoles = await context.UserRoles.Where(item => item.UserId == userId).ToListAsync();
        if (existingUserRoles.Count > 0)
        {
            context.UserRoles.RemoveRange(existingUserRoles);
        }

        string normalizedRoleName = MembershipRoles.Normalize(roleName);

        string roleId = await context.Roles
            .Where(role => role.Name == normalizedRoleName)
            .Select(role => role.Id)
            .SingleAsync();

        context.UserRoles.Add(new IdentityUserRole<string>
        {
            UserId = userId,
            RoleId = roleId
        });

        await context.SaveChangesAsync();
    }

    private static string NormalizeEmail(string email) =>
        (email ?? string.Empty).Trim().ToUpperInvariant();

    private static string? EncodeFotoPerfil(byte[]? fotoPerfil) =>
        fotoPerfil is null || fotoPerfil.Length == 0
            ? null
            : Convert.ToBase64String(fotoPerfil);

    private static byte[]? DecodeFotoPerfil(string? fotoPerfil)
    {
        if (string.IsNullOrWhiteSpace(fotoPerfil))
        {
            return null;
        }

        string base64 = fotoPerfil.Trim();
        int commaIndex = base64.IndexOf(',');
        if (commaIndex >= 0)
        {
            base64 = base64[(commaIndex + 1)..];
        }

        return Convert.FromBase64String(base64);
    }

    private static ValidationException UserNotFound() =>
        new([
            new ValidationError("User", "El usuario no existe.")
        ]);
}
