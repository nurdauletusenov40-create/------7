using CampusConnect.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(student => student.Email).IsUnique();
            entity.Property(student => student.FirstName).HasMaxLength(60).IsRequired();
            entity.Property(student => student.LastName).HasMaxLength(60).IsRequired();
            entity.Property(student => student.Specialty).HasMaxLength(100).IsRequired();
            entity.Property(student => student.Email).HasMaxLength(254).IsRequired().UseCollation("NOCASE");
            entity.Property(student => student.ProfileImagePath).HasMaxLength(200);
        });
    }
}
