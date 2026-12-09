namespace InventorySystem.Domain.Entities;

public class Equipamento
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string NumeroPatrimonio { get; private set; }
    public decimal Valor { get; private set; }
    public Guid SetorId { get; private set; }
    public Setor Setor { get; private set; } = null!;

    public Equipamento(string nome, string numeroPatrimonio, decimal valor, Guid setorId)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        NumeroPatrimonio = numeroPatrimonio;
        Valor = valor;
        SetorId = setorId;
    }

    public void AtualizarDados(string nome, string numeroPatrimonio, decimal valor, Guid setorId)
    {
        Nome = nome;
        NumeroPatrimonio = numeroPatrimonio;
        Valor = valor;
        SetorId = setorId;
    }
}
