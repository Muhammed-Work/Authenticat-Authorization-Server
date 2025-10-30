using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthenticatServer.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Institution> Institutions { get; set; }
        public DbSet<NormalUser> NormalUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(a => a.Institution)
                .WithOne(i => i.ApplicationUser)
                .HasForeignKey<Institution>(i => i.ApplicationUserId);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(a => a.NormalUser)
                .WithOne(n => n.ApplicationUser)
                .HasForeignKey<NormalUser>(n => n.ApplicationUserId);
        }
    }
}
