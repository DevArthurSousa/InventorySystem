using InventorySystem.Domain.Entities;
using InventorySystem.Domain.Interfaces;
using InventorySystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace InventorySystem.Infrastructure.Repositories;
public class EquipamentoRepository(AppDbContext context) : RepositoryBase<Equipamento>(context), IEquipamentoRepository
{
    public IEnumerable<Equipamento> ObterComSetor() => _dbSet.Include(e => e.Setor).AsNoTracking().ToList();
    public Equipamento? ObterComSetor(Guid id) => _dbSet.Include(e => e.Setor).AsNoTracking().SingleOrDefault(e => e.Id == id);
    public bool ExisteNoSetor(Guid setorId) => _dbSet.Any(e => e.SetorId == setorId);
}
