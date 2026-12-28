using Microsoft.EntityFrameworkCore;
using ResourceMatcher.Api.Models;
namespace ResourceMatcher.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Employee>().Property(x => x.Name).HasMaxLength(120).IsRequired();
        modelBuilder.Entity<Employee>().Property(x => x.Email).HasMaxLength(180).IsRequired();
        modelBuilder.Entity<Employee>().Property(x => x.Skills).HasMaxLength(1000);
        modelBuilder.Entity<Employee>().Property(x => x.Summary).HasMaxLength(2000);
    }
}
