using AutoMapper;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Compartilhaai.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InspecaoController(IInspecaoService service, IMapper mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<InspecaoPaginacaoViewModel>> Get(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanho = 10)
    {
        if (pagina < 1 || tamanho < 1 || tamanho > 100)
            return BadRequest("Parâmetros de paginação inválidos.");

        var inspecoes = await service.ListarInspecoesAsync(pagina, tamanho);
        var viewModelList = mapper.Map<IEnumerable<InspecaoViewModel>>(inspecoes);

        var viewModel = new InspecaoPaginacaoViewModel
        {
            Inspecoes = viewModelList,
            CurrentPage = pagina,
            PageSize = tamanho
        };

        return Ok(viewModel);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<InspecaoViewModel>> Get(long id)
    {
        var inspecao = await service.ObterInspecaoPorIdAsync(id);
        if (inspecao == null)
            return NotFound();

        return Ok(mapper.Map<InspecaoViewModel>(inspecao));
    }

    [Authorize(Roles = "analista,gerente")]
    [HttpPost]
    public async Task<ActionResult<InspecaoViewModel>> Post([FromBody] InspecaoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<InspecaoModel>(viewModel);
        await service.RegistrarInspecaoAsync(model, viewModel.EmailNotificacao);

        var response = mapper.Map<InspecaoViewModel>(model);
        return CreatedAtAction(nameof(Get), new { id = model.InspecaoId }, response);
    }

    [Authorize(Roles = "gerente")]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        await service.DeletarInspecaoAsync(id);
        return NoContent();
    }
}