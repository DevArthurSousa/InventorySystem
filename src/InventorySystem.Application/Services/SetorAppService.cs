using InventorySystem.Application.DTOs;
using InventorySystem.Domain.Entities;
using InventorySystem.Domain.Exceptions;
using InventorySystem.Domain.Interfaces;
namespace InventorySystem.Application.Services;

public class SetorAppService(ISetorRepository repository, IEquipamentoRepository equipamentos, IUnitOfWork unitOfWork)
{
    private static SetorResponseDto Mapear(Setor s) => new(s.Id, s.Nome, s.Sigla, s.NumeroSala);
    public IEnumerable<SetorResponseDto> Listar() => repository.ObterTodos().OrderBy(s => s.Nome).Select(Mapear).ToList();
    public SetorResponseDto? ObterPorId(Guid id) => repository.ObterPorId(id) is { } s ? Mapear(s) : null;

    public async Task<SetorResponseDto> Cadastrar(SetorRequestDto dto)
    {
        Validar(dto);
        var setor = new Setor(dto.Nome.Trim(), dto.Sigla.Trim(), dto.NumeroSala);
        repository.Adicionar(setor);
        await unitOfWork.CommitAsync();
        return Mapear(setor);
    }
    public async Task Atualizar(Guid id, SetorRequestDto dto)
    {
        var setor = repository.ObterPorId(id) ?? throw new KeyNotFoundException("Setor não encontrado.");
        Validar(dto);
        setor.AtualizarDados(dto.Nome.Trim(), dto.Sigla.Trim(), dto.NumeroSala);
        repository.Atualizar(setor);
        await unitOfWork.CommitAsync();
    }
    public async Task Excluir(Guid id)
    {
        var setor = repository.ObterPorId(id) ?? throw new KeyNotFoundException("Setor não encontrado.");
        // RN01: não excluir um setor que ainda possui equipamentos.
        if (equipamentos.ExisteNoSetor(id))
            throw new RegraNegocioException("Não é possível excluir um setor com equipamentos vinculados.");
        repository.Remover(setor);
        await unitOfWork.CommitAsync();
    }
    private static void Validar(SetorRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length > 150 || string.IsNullOrWhiteSpace(dto.Sigla) || dto.Sigla.Length > 20)
            throw new RegraNegocioException("Informe nome e sigla válidos.");
        if (dto.NumeroSala < 0) throw new RegraNegocioException("O número da sala não pode ser negativo.");
    }
}
