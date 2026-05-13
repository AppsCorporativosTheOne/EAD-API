using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Tarefas.Correcao.Commands.AvaliarEntregaTarefa;
using THEONEEAD.Application.Features.Tarefas.Correcao.Queries.ListarEntregasParaCorrecao;
using THEONEEAD.Application.Features.Tarefas.Correcao.Queries.ObterEntregaParaCorrecao;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("correcoes/tarefas")]
[Authorize(Roles = EadAuthRoles.ProfessorOuAdministrador)]
public sealed class TarefasCorrecaoController : ControllerBase
{
    private readonly ISender _mediator;

    public TarefasCorrecaoController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lista entregas (MongoDB) com filtros opcionais.
    /// Se <paramref name="todas"/> for <c>true</c>, ignora o filtro de situação. Caso contrário,
    /// <paramref name="apenasPendentes"/> omisso equivale a <c>true</c> (fila de correção).
    /// </summary>
    [HttpGet("entregas")]
    public async Task<IActionResult> Listar(
        [FromQuery] bool? apenasPendentes,
        [FromQuery] bool todas = false,
        [FromQuery] int? cursoAcademicoId = null,
        [FromQuery] int? conteudoId = null,
        [FromQuery] int? estudanteId = null,
        [FromQuery] int limite = 100,
        CancellationToken cancellationToken = default)
    {
        bool? filtroPendente = todas ? null : apenasPendentes ?? true;
        var result = await _mediator.Send(
            new ListarEntregasParaCorrecaoQuery(filtroPendente, cursoAcademicoId, conteudoId, estudanteId, limite),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("entregas/{entregaId}")]
    public async Task<IActionResult> Obter(string entregaId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObterEntregaParaCorrecaoQuery(entregaId), cancellationToken);
        return Ok(result);
    }

    [HttpPost("entregas/{entregaId}/avaliar")]
    public async Task<IActionResult> Avaliar(string entregaId, [FromBody] AvaliarEntregaTarefaRequest body, CancellationToken cancellationToken)
    {
        await _mediator.Send(new AvaliarEntregaTarefaCommand(entregaId, body.Nota, body.ComentarioCorrecao), cancellationToken);
        return NoContent();
    }
}

public sealed class AvaliarEntregaTarefaRequest
{
    public decimal Nota { get; set; }
    public string? ComentarioCorrecao { get; set; }
}
