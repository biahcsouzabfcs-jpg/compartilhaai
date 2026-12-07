using AutoMapper;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Compartilhaai.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificacaoController(INotificacaoService service, IMapper mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<NotificacaoPaginacaoViewModel>> Get(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanho = 10)
    {
        if (pagina < 1 || tamanho < 1 || tamanho > 100)
            return BadRequest("Parâmetros de paginação inválidos.");

        var notificacoes = await service.ListarNotificacoesAsync(pagina, tamanho);
        var viewModelList = mapper.Map<IEnumerable<NotificacaoViewModel>>(notificacoes);

        var viewModel = new NotificacaoPaginacaoViewModel
        {
            Notificacoes = viewModelList,
            CurrentPage = pagina,
            PageSize = tamanho
        };

        return Ok(viewModel);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<NotificacaoViewModel>> Get(long id)
    {
        var notificacao = await service.ObterNotificacaoPorIdAsync(id);
        if (notificacao == null)
            return NotFound();

        return Ok(mapper.Map<NotificacaoViewModel>(notificacao));
    }

    [Authorize(Roles = "analista,gerente")]
    [HttpPost]
    public async Task<ActionResult<NotificacaoViewModel>> Post([FromBody] NotificacaoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var model = mapper.Map<NotificacaoModel>(viewModel);
        await service.EnviarNotificacaoAsync(model);

        var response = mapper.Map<NotificacaoViewModel>(model);
        return CreatedAtAction(nameof(Get), new { id = model.NotificacaoId }, response);
    }

    [Authorize]
    [HttpPatch("{id:long}/lida")]
    public async Task<ActionResult> MarcarComoLida(long id)
    {
        await service.MarcarComoLidaAsync(id);
        return NoContent();
    }

    [Authorize(Roles = "gerente")]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id)
    {
        await service.DeletarNotificacaoAsync(id);
        return NoContent();
    }
}