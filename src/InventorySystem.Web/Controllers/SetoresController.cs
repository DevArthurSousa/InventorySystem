using InventorySystem.Application.DTOs;
using InventorySystem.Application.Services;
using InventorySystem.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace InventorySystem.Web.Controllers;

public class SetoresController(SetorAppService service) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(service.Listar());

    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View(new SetorRequestDto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(SetorRequestDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.Cadastrar(model);
                TempData["Sucesso"] = "Cadastro realizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (DbUpdateException) { ModelState.AddModelError(string.Empty, "Não foi possível salvar no banco de dados."); }
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Editar(Guid id)
    {
        var item = service.ObterPorId(id);
        if (item is null) return NotFound();
        var model = new SetorRequestDto { Nome = item.Nome, Sigla = item.Sigla, NumeroSala = item.NumeroSala };
        ViewBag.Id = id;
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, SetorRequestDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.Atualizar(id, model);
                TempData["Sucesso"] = "Registro atualizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (RegraNegocioException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (DbUpdateException) { ModelState.AddModelError(string.Empty, "Não foi possível atualizar no banco de dados."); }
        }
        ViewBag.Id = id;
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(Guid id)
    {
        try
        {
            await service.Excluir(id);
            TempData["Sucesso"] = "Registro excluído com sucesso.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (RegraNegocioException ex) { TempData["Erro"] = ex.Message; }
        catch (DbUpdateException) { TempData["Erro"] = "Não foi possível excluir o registro; verifique os vínculos existentes."; }
        return RedirectToAction(nameof(Index));
    }
}
