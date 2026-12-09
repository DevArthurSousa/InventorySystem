using InventorySystem.Application.DTOs;
using InventorySystem.Application.Services;
using InventorySystem.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace InventorySystem.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class EquipamentosController(EquipamentoAppService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<EquipamentoResponseDto>> Listar() => Ok(service.Listar());

    [HttpGet("{id:guid}")]
    public ActionResult<EquipamentoResponseDto> ObterPorId(Guid id)
    {
        var item = service.ObterPorId(id);
        if (item is null) return NotFound(new { mensagem = "Equipamento não encontrado." });
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EquipamentoResponseDto>> Post(EquipamentoRequestDto dto)
    {
        try
        {
            var item = await service.Cadastrar(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = item.Id }, item);
        }
        catch (RegraNegocioException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (DbUpdateException) { return BadRequest(new { mensagem = "Não foi possível gravar o equipamento." }); }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, EquipamentoRequestDto dto)
    {
        try
        {
            await service.Atualizar(id, dto);
            return Ok(service.ObterPorId(id));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        catch (RegraNegocioException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (DbUpdateException) { return BadRequest(new { mensagem = "Não foi possível atualizar o equipamento." }); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await service.Excluir(id);
            return Ok(new { mensagem = "Equipamento excluído." });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        catch (DbUpdateException) { return BadRequest(new { mensagem = "Não foi possível excluir o equipamento." }); }
    }
}
