using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Tarefas.Commands.EntregarTarefa;
using THEONEEAD.Application.Features.Tarefas.Queries.ListarTarefasPendentes;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("tarefas")]
[Authorize(Roles = EadAuthRoles.AlunoOuProfessor)]
public sealed class TarefasController : ControllerBase
{
    private readonly ISender _mediator;

    public TarefasController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{conteudoId:int}/entregar")]
    public async Task<IActionResult> Entregar(int conteudoId, [FromBody] EntregarTarefaBody? body, CancellationToken cancellationToken)
    {
        await _mediator.Send(new EntregarTarefaCommand(conteudoId, body?.Observacao, body?.UrlArquivo), cancellationToken);
        return NoContent();
    }

    [HttpGet("pendentes")]
    public async Task<IActionResult> Pendentes(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarTarefasPendentesQuery(), cancellationToken);
        return Ok(result);
    }
}

public sealed class EntregarTarefaBody
{
    public string? Observacao { get; set; }
    public string? UrlArquivo { get; set; }
}
