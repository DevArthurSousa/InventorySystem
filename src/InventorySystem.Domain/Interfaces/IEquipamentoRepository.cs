using InventorySystem.Domain.Entities;
namespace InventorySystem.Domain.Interfaces;
public interface IEquipamentoRepository : IRepository<Equipamento>
{
    IEnumerable<Equipamento> ObterComSetor();
    Equipamento? ObterComSetor(Guid id);
    bool ExisteNoSetor(Guid setorId);
}
