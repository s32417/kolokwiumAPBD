using kolokwiumAPBD.Entities;
using Microsoft.EntityFrameworkCore;

namespace kolokwiumAPBD.Data;

public class DatabaseContext : DbContext
{
    public DbSet<Nursery> Nurseries { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<TreeSpecies> TreeSpecies { get; set; }
    public DbSet<Responsible> Responsibles { get; set; }
    public DbSet<SeedlingBatch> SeedlingBatches { get; set; }
    
    protected DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions options) : base(options)
    {
    }
    
}