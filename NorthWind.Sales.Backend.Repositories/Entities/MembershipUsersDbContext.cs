using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NorthWind.Membership.Backend.AspNetIdentity.Options;

namespace NorthWind.Sales.Backend.Repositories.Entities;

internal class MembershipUsersDbContext(
    IOptions<MembershipDBOptions> options)
    : IdentityDbContext<MembershipUser>, IMembershipUsersDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(options.Value.ConnectionString);
        }
        base.OnConfiguring(optionsBuilder);
    }
}
