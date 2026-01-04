using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace AuthService.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {

    }
    public class ApplicationRole : IdentityRole<Guid>
    {

    }
    public class AuthDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {

        public AuthDbContext(DbContextOptions<AuthDbContext> options)
                : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationRole>().HasData(
                new ApplicationRole
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    Name = RoleNames.Admin,
                    NormalizedName = RoleNames.Admin.ToUpper(),
                    ConcurrencyStamp = "00000000-0000-0000-0000-000000000001"
                },
                new ApplicationRole
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                    Name = RoleNames.Organizer,
                    NormalizedName = RoleNames.Organizer.ToUpper(),
                    ConcurrencyStamp = "00000000-0000-0000-0000-000000000002"
                },
                new ApplicationRole
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                    Name = RoleNames.Customer,
                    NormalizedName = RoleNames.Customer.ToUpper(),
                    ConcurrencyStamp = "00000000-0000-0000-0000-000000000003"
                }
            );
        }
    }
}
