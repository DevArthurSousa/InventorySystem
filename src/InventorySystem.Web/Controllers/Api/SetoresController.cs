using InventorySystem.Application.DTOs;
using InventorySystem.Application.Services;
using Microsoft.AspNetCore.Mvc;
namespace InventorySystem.Web.Controllers.Api;
[ApiController]
[Route("api/[controller]")]
public class SetoresController(SetorAppService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<SetorResponseDto>> Listar() => Ok(service.Listar());
}
