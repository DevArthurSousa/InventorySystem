using InventorySystem.Domain.Entities;
using InventorySystem.Domain.Interfaces;
using InventorySystem.Infrastructure.Data;
namespace InventorySystem.Infrastructure.Repositories;
public class SetorRepository(AppDbContext context) : RepositoryBase<Setor>(context), ISetorRepository { }
