namespace InventorySystem.Domain.Interfaces;
public interface IUnitOfWork { Task<int> CommitAsync(); }
