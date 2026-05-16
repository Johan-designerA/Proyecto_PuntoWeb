namespace NorthWind.Sales.Backend.Repositories.Entities;

internal class MembershipUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public byte[]? FotoPerfil { get; set; }
}
