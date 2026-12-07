using AutoMapper;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Compartilhaai.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PontoColetaController(IPontoColetaService service, IMapper mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PontoColetaPaginacaoViewModel>> Get(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanho = 10)
    {
        if (pagina < 1 || tamanho < 1 || tamanho > 100)
            return BadRequest("Parâmetros de paginação inválidos.");

        var pontos = await service.ListarPontosColetaAsync(pagina, tamanho);
        var viewModelList = mapper.Map<IEnumerable<PontoColetaViewModel>>(pontos);

        var viewModel = new PontoColetaPaginacaoViewModel
        {
            PontosColeta = viewModelList,
            CurrentPage = pagina,
            PageSize = tamanho
        };

        return Ok(viewModel);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<PontoColetaViewModel>> Get(long id)
    {
        var ponto = await service.ObterPontoColetaPorIdAsync(id);
        if (ponto == null)
            return NotFound();

        return Ok(mapper.Map<PontoColetaViewModel>(ponto));
    }

    [Authorize(Roles = "gerente")]
    [HttpPost]
    public async Task<ActionResult<PontoColetaViewModel>> Post([FromBody] PontoColetaCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<PontoColetaModel>(viewModel);
        await service.CriarPontoColetaAsync(model);

        var response = mapper.Map<PontoColetaViewModel>(model);
        return CreatedAtAction(nameof(Get), new { id = model.PontoColetaId }, response);
    }

    [Authorize(Roles = "gerente")]
    [HttpPut("{id:long}")]
    public async Task<ActionResult> Put(long id, [FromBody] PontoColetaCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<PontoColetaModel>(viewModel);
        model.PontoColetaId = id;
        await service.AtualizarPontoColetaAsync(model);

        return NoContent();
    }

    [Authorize(Roles = "gerente")]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        await service.DeletarPontoColetaAsync(id);
        return NoContent();
    }
}