using InventorySystem.Domain.Interfaces;
using InventorySystem.Infrastructure.Data;
namespace InventorySystem.Infrastructure.Utils;
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> CommitAsync() => context.SaveChangesAsync();
}
