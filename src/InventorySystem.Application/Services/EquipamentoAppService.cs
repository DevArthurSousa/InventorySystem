using InventorySystem.Application.DTOs;
using InventorySystem.Domain.Entities;
using InventorySystem.Domain.Exceptions;
using InventorySystem.Domain.Interfaces;
namespace InventorySystem.Application.Services;

public class EquipamentoAppService(IEquipamentoRepository repository, ISetorRepository setores, IUnitOfWork unitOfWork)
{
    private static EquipamentoResponseDto Mapear(Equipamento e) => new(e.Id, e.Nome, e.NumeroPatrimonio, e.Valor, e.SetorId, e.Setor.Nome);
    public IEnumerable<EquipamentoResponseDto> Listar() => repository.ObterComSetor().OrderBy(e => e.Nome).Select(Mapear).ToList();
    public EquipamentoResponseDto? ObterPorId(Guid id) => repository.ObterComSetor(id) is { } e ? Mapear(e) : null;

    public async Task<EquipamentoResponseDto> Cadastrar(EquipamentoRequestDto dto)
    {
        var setor = Validar(dto);
        var equipamento = new Equipamento(dto.Nome.Trim(), dto.NumeroPatrimonio.Trim(), dto.Valor, dto.SetorId);
        repository.Adicionar(equipamento);
        await unitOfWork.CommitAsync();
        return new(equipamento.Id, equipamento.Nome, equipamento.NumeroPatrimonio, equipamento.Valor, equipamento.SetorId, setor.Nome);
    }
    public async Task Atualizar(Guid id, EquipamentoRequestDto dto)
    {
        var equipamento = repository.ObterPorId(id) ?? throw new KeyNotFoundException("Equipamento não encontrado.");
        Validar(dto);
        equipamento.AtualizarDados(dto.Nome.Trim(), dto.NumeroPatrimonio.Trim(), dto.Valor, dto.SetorId);
        repository.Atualizar(equipamento);
        await unitOfWork.CommitAsync();
    }
    public async Task Excluir(Guid id)
    {
        var equipamento = repository.ObterPorId(id) ?? throw new KeyNotFoundException("Equipamento não encontrado.");
        repository.Remover(equipamento);
        await unitOfWork.CommitAsync();
    }
    private Setor Validar(EquipamentoRequestDto dto)
    {
        // RN02: valor negativo não é permitido no cadastro nem na edição.
        if (dto.Valor < 0) throw new RegraNegocioException("O valor do equipamento não pode ser negativo.");
        if (dto.Valor > 9999999999999999.99m || decimal.Round(dto.Valor, 2) != dto.Valor)
            throw new RegraNegocioException("Informe um valor válido com até duas casas decimais.");
        if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length > 150 || string.IsNullOrWhiteSpace(dto.NumeroPatrimonio) || dto.NumeroPatrimonio.Length > 50)
            throw new RegraNegocioException("Informe nome e patrimônio válidos.");
        return setores.ObterPorId(dto.SetorId) ?? throw new RegraNegocioException("Selecione um setor existente.");
    }
}
