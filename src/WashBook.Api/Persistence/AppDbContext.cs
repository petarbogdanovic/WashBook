using Microsoft.EntityFrameworkCore;
using WashBook.Api.Models;

namespace WashBook.Api.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CarWash> CarWashes => Set<CarWash>();
    public DbSet<Worker> Workers => Set<Worker>();
    public DbSet<WorkerCarWash> WorkerCarWashes => Set<WorkerCarWash>();
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}