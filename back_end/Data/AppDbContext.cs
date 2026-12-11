using Microsoft.EntityFrameworkCore;
using Models;

namespace Data;

public class AppDbContext: DbContext 
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Person> People => Set<Person>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        
        modelBuilder.Entity<Person>()
            .HasIndex(p => p.UserId);
        
        modelBuilder.Entity<Person>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.UserId);
        
    }
    
}