using InventorySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace InventorySystem.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Setor> Setores => Set<Setor>();
    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
