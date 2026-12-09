namespace InventorySystem.Domain.Entities;

public class Setor
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Sigla { get; private set; }
    public int NumeroSala { get; private set; }
    public ICollection<Equipamento> Equipamentos { get; private set; } = new List<Equipamento>();

    public Setor(string nome, string sigla, int numeroSala)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Sigla = sigla;
        NumeroSala = numeroSala;
    }

    public void AtualizarDados(string nome, string sigla, int numeroSala)
    {
        Nome = nome;
        Sigla = sigla;
        NumeroSala = numeroSala;
    }
}
