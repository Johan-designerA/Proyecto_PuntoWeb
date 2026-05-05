using Microsoft.EntityFrameworkCore;

namespace NorthWind.Sales.Backend.Repositories.Interfaces;

internal interface IMembershipUsersDbContext
{
    DbSet<MembershipUser> Users { get; }
    DbSet<IdentityRole> Roles { get; }
    DbSet<IdentityUserRole<string>> UserRoles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
