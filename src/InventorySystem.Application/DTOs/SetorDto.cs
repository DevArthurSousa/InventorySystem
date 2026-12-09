using System.ComponentModel.DataAnnotations;
namespace InventorySystem.Application.DTOs;
public class SetorRequestDto
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(150)]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe a sigla."), StringLength(20)]
    public string Sigla { get; set; } = string.Empty;
    [Display(Name = "Número da sala"), Range(0, int.MaxValue)]
    public int NumeroSala { get; set; }
}
public record SetorResponseDto(Guid Id, string Nome, string Sigla, int NumeroSala);
