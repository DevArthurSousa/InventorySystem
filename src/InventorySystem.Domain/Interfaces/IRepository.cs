namespace InventorySystem.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    void Adicionar(T entidade);
    void Atualizar(T entidade);
    T? ObterPorId(Guid id);
    IEnumerable<T> ObterTodos();
    void Remover(T entidade);
}
