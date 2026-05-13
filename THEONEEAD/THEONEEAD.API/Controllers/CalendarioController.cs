using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Calendario.Commands.AtualizarCalendarioEvento;
using THEONEEAD.Application.Features.Calendario.Commands.CriarCalendarioEvento;
using THEONEEAD.Application.Features.Calendario.Commands.ExcluirCalendarioEvento;
using THEONEEAD.Application.Features.Calendario.Queries.ListarCalendarioEventos;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("calendario")]
public sealed class CalendarioController : ControllerBase
{
    private readonly ISender _mediator;

    public CalendarioController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("eventos")]
    [Authorize(Roles = EadAuthRoles.TodosEadAutenticados)]
    public async Task<IActionResult> Listar([FromQuery] string start, [FromQuery] string end, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(start) || string.IsNullOrWhiteSpace(end))
            return BadRequest("Informe start e end em ISO 8601 (formato FullCalendar).");

        var list = await _mediator.Send(new ListarCalendarioEventosQuery(start.Trim(), end.Trim()), cancellationToken);
        return Ok(list);
    }

    [HttpPost("eventos")]
    [Authorize(Roles = EadAuthRoles.Administrador)]
    public async Task<ActionResult<string>> Criar([FromBody] CalendarioEventoCriarRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CriarCalendarioEventoCommand(
                body.Title,
                body.Start,
                body.End,
                body.AllDay,
                body.BackgroundColor,
                body.BorderColor,
                body.TextColor),
            cancellationToken);

        return Ok(id);
    }

    [HttpPatch("eventos/{id}")]
    [Authorize(Roles = EadAuthRoles.Administrador)]
    public async Task<IActionResult> Atualizar(string id, [FromBody] CalendarioEventoPatchRequest body, CancellationToken cancellationToken)
    {
        var ok = await _mediator.Send(
            new AtualizarCalendarioEventoCommand(
                id,
                body.Title,
                body.Start,
                body.End,
                body.AllDay,
                body.BackgroundColor,
                body.BorderColor,
                body.TextColor),
            cancellationToken);

        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("eventos/{id}")]
    [Authorize(Roles = EadAuthRoles.Administrador)]
    public async Task<IActionResult> Excluir(string id, CancellationToken cancellationToken)
    {
        var ok = await _mediator.Send(new ExcluirCalendarioEventoCommand(id), cancellationToken);
        return ok ? NoContent() : NotFound();
    }
}

/// <summary>Corpo compatível com <see href="https://fullcalendar.io/docs/event-object">Event Object</see> (camelCase via JSON).</summary>
public sealed class CalendarioEventoCriarRequest
{
    public string Title { get; set; } = string.Empty;
    public string Start { get; set; } = string.Empty;
    public string? End { get; set; }
    public bool AllDay { get; set; }
    public string? BackgroundColor { get; set; }
    public string? BorderColor { get; set; }
    public string? TextColor { get; set; }
}

public sealed class CalendarioEventoPatchRequest
{
    public string? Title { get; set; }
    public string? Start { get; set; }
    public string? End { get; set; }
    public bool? AllDay { get; set; }
    public string? BackgroundColor { get; set; }
    public string? BorderColor { get; set; }
    public string? TextColor { get; set; }
}
