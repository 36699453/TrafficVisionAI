using Microsoft.EntityFrameworkCore;
using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Camera> Cameras => Set<Camera>();

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    public DbSet<Violation> Violations => Set<Violation>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}