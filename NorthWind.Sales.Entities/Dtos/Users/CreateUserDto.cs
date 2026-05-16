namespace NorthWind.Sales.Entities.Dtos.Users;

public class CreateUserDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? FotoPerfil { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; } = true;
}
