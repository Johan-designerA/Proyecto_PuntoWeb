namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Repositories;

public interface IUsersRepository
{
    Task<PagedResultDto<UserDto>> GetUsers(PagedRequestDto request);
    Task<UserDto?> GetUser(string userId);
    Task<UserDto?> GetUserByEmail(string email);
    Task<UserDto> CreateUser(CreateUserDto user);
    Task<UserDto> UpdateUser(string userId, UpdateUserDto user);
    Task<UserDto> UpdateProfilePhoto(string userId, string? fotoPerfil);
    Task DeleteUser(string userId);
    Task<bool> IsLastAdministrator(string userId);
}
