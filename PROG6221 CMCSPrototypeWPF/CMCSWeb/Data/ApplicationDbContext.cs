using CMCSWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CMCSWeb.Data
{
    // DbContext that extends IdentityDbContext to include Identity tables + our custom tables
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for our entities
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimItem> ClaimItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Claim entity
            builder.Entity<Claim>(entity =>
            {
                entity.HasKey(e => e.ClaimId);
                entity.HasIndex(e => e.LecturerId);
                entity.HasIndex(e => e.ClaimMonth);
                entity.HasIndex(e => e.Status);
                
                // Relationship: One lecturer can have many claims
                entity.HasOne(c => c.Lecturer)
                    .WithMany(u => u.Claims)
                    .HasForeignKey(c => c.LecturerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure ClaimItem entity
            builder.Entity<ClaimItem>(entity =>
            {
                entity.HasKey(e => e.ClaimItemId);
                
                // Relationship: One claim can have many items
                entity.HasOne(ci => ci.Claim)
                    .WithMany(c => c.Items)
                    .HasForeignKey(ci => ci.ClaimId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}



