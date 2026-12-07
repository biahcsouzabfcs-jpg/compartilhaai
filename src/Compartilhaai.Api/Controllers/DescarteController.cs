using AutoMapper;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Compartilhaai.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DescarteController(IDescarteService service, IMapper mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<DescartePaginacaoViewModel>> Get(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanho = 10)
    {
        if (pagina < 1 || tamanho < 1 || tamanho > 100)
            return BadRequest("Parâmetros de paginação inválidos.");

        var descartes = await service.ListarDescartesAsync(pagina, tamanho);
        var viewModelList = mapper.Map<IEnumerable<DescarteViewModel>>(descartes);

        var viewModel = new DescartePaginacaoViewModel
        {
            Descartes = viewModelList,
            CurrentPage = pagina,
            PageSize = tamanho
        };

        return Ok(viewModel);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<DescarteViewModel>> Get(long id)
    {
        var descarte = await service.ObterDescartePorIdAsync(id);
        if (descarte == null)
            return NotFound();

        return Ok(mapper.Map<DescarteViewModel>(descarte));
    }

    [Authorize(Roles = "operador,analista,gerente")]
    [HttpPost]
    public async Task<ActionResult<DescarteViewModel>> Post([FromBody] DescarteCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<DescarteModel>(viewModel);
        await service.RegistrarDescarteAsync(model);

        var response = mapper.Map<DescarteViewModel>(model);
        return CreatedAtAction(nameof(Get), new { id = model.DescarteId }, response);
    }

    [Authorize(Roles = "analista,gerente")]
    [HttpPut("{id:long}")]
    public async Task<ActionResult> Put(long id, [FromBody] DescarteCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<DescarteModel>(viewModel);
        model.DescarteId = id;
        await service.AtualizarDescarteAsync(model);

        return NoContent();
    }

    [Authorize(Roles = "gerente")]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        await service.DeletarDescarteAsync(id);
        return NoContent();
    }
}