using FCMS_System.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Data
{
    public class FCMS_SystemIdentityContext : IdentityDbContext<FCMSUser>
    {
        public FCMS_SystemIdentityContext(DbContextOptions<FCMS_SystemIdentityContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Override default Identity table names
            builder.Entity<FCMSUser>(b =>
            {
                b.ToTable("Users"); // replaces AspNetUsers
            });

            builder.Entity<IdentityRole>(b =>
            {
                b.ToTable("Roles"); // replaces AspNetRoles
            });

            builder.Entity<IdentityUserRole<string>>(b =>
            {
                b.ToTable("UserRoles"); // replaces AspNetUserRoles
            });

            builder.Entity<IdentityUserClaim<string>>(b =>
            {
                b.ToTable("UserClaims"); // replaces AspNetUserClaims
            });

            builder.Entity<IdentityUserLogin<string>>(b =>
            {
                b.ToTable("UserLogins"); // replaces AspNetUserLogins
            });

            builder.Entity<IdentityRoleClaim<string>>(b =>
            {
                b.ToTable("RoleClaims"); // replaces AspNetRoleClaims
            });

            builder.Entity<IdentityUserToken<string>>(b =>
            {
                b.ToTable("UserTokens"); // replaces AspNetUserTokens
            });
        }
    }
}
