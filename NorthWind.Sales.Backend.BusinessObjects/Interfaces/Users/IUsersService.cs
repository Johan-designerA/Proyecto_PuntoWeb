namespace NorthWind.Sales.Backend.BusinessObjects.Interfaces.Users;

public interface IUsersService
{
    Task<UserDto?> GetCurrentAsync();
    Task<PagedResultDto<UserDto>> GetPagedAsync(PagedRequestDto request);
    Task<UserDto?> GetByIdAsync(string userId);
    Task<UserDto> CreateAsync(CreateUserDto user);
    Task<UserDto> UpdateAsync(string userId, UpdateUserDto user);
    Task<UserDto> UpdateCurrentProfilePhotoAsync(UpdateProfilePhotoDto profilePhoto);
    Task DeleteAsync(string userId);
}
