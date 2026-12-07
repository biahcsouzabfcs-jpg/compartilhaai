using AutoMapper;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Compartilhaai.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipamentoController(IEquipamentoService service, IMapper mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<EquipamentoPaginacaoViewModel>> Get(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanho = 10)
    {
        if (pagina < 1 || tamanho < 1 || tamanho > 100)
            return BadRequest("Parâmetros de paginação inválidos.");

        var equipamentos = await service.ListarEquipamentosAsync(pagina, tamanho);
        var viewModelList = mapper.Map<IEnumerable<EquipamentoViewModel>>(equipamentos);

        var viewModel = new EquipamentoPaginacaoViewModel
        {
            Equipamentos = viewModelList,
            CurrentPage = pagina,
            PageSize = tamanho
        };

        return Ok(viewModel);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<EquipamentoViewModel>> Get(long id)
    {
        var equipamento = await service.ObterEquipamentoPorIdAsync(id);
        if (equipamento == null)
            return NotFound();

        return Ok(mapper.Map<EquipamentoViewModel>(equipamento));
    }

    [Authorize(Roles = "operador,analista,gerente")]
    [HttpPost]
    public async Task<ActionResult<EquipamentoViewModel>> Post([FromBody] EquipamentoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<EquipamentoModel>(viewModel);
        await service.CriarEquipamentoAsync(model);

        var response = mapper.Map<EquipamentoViewModel>(model);
        return CreatedAtAction(nameof(Get), new { id = model.EquipamentoId }, response);
    }

    [Authorize(Roles = "analista,gerente")]
    [HttpPut("{id:long}")]
    public async Task<ActionResult> Put(long id, [FromBody] EquipamentoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<EquipamentoModel>(viewModel);
        model.EquipamentoId = id;
        await service.AtualizarEquipamentoAsync(model);

        return NoContent();
    }

    [Authorize(Roles = "gerente")]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        await service.DeletarEquipamentoAsync(id);
        return NoContent();
    }
}