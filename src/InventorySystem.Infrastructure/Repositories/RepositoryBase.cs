using InventorySystem.Domain.Interfaces;
using InventorySystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace InventorySystem.Infrastructure.Repositories;

public class RepositoryBase<T> : IRepository<T> where T : class
{
    protected readonly DbSet<T> _dbSet;
    public RepositoryBase(AppDbContext context) => _dbSet = context.Set<T>();
    public virtual void Adicionar(T entidade) => _dbSet.Add(entidade);
    public virtual void Atualizar(T entidade) => _dbSet.Update(entidade);
    public virtual T? ObterPorId(Guid id) => _dbSet.Find(id);
    public virtual IEnumerable<T> ObterTodos() => _dbSet.ToList();
    public virtual void Remover(T entidade) => _dbSet.Remove(entidade);
}
