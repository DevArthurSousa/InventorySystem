using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace InventorySystem.Application.DTOs;
public class EquipamentoRequestDto
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(150)]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe o patrimônio."), StringLength(50), Display(Name = "Número de patrimônio")]
    public string NumeroPatrimonio { get; set; } = string.Empty;
    [JsonRequired, Display(Name = "Valor (R$)")]
    public decimal Valor { get; set; }
    [Display(Name = "Setor")]
    public Guid SetorId { get; set; }
}
public record EquipamentoResponseDto(Guid Id, string Nome, string NumeroPatrimonio, decimal Valor, Guid SetorId, string SetorNome);
