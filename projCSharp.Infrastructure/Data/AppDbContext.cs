using Microsoft.EntityFrameworkCore;
using projCSharp.Domain;
using projCSharp.Domain.Entities;

namespace projCSharp.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    :base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Users restrictions:
        var user = modelBuilder.Entity<User>();
        user.HasIndex(u => u.Email)
            .IsUnique();
        user.HasIndex(u => u.NumDoc)
            .IsUnique();

        // Roles restrictions:
        var role = modelBuilder.Entity<Role>();
        role.HasIndex(a => a.RoleName)
            .IsUnique();
        
        base.OnModelCreating(modelBuilder);
    }
    

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    
}