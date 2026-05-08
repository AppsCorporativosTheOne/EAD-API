using MediatR;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Features.Admin.Commands.CriarConteudo;
using THEONEEAD.Application.Features.Admin.Commands.CriarCursoEad;
using THEONEEAD.Application.Features.Admin.Commands.CriarDisciplinaEad;
using THEONEEAD.Application.Features.Admin.Commands.DefinirDependencia;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("admin")]
public sealed class AdminController : ControllerBase
{
    private readonly ISender _mediator;

    public AdminController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("cursos")]
    public async Task<ActionResult<int>> CriarCurso([FromBody] CriarCursoEadRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CriarCursoEadCommand(body.CursoAcademicoId, body.Nome, body.Sequencial), cancellationToken);
        return Ok(id);
    }

    [HttpPost("cursos/{cursoEadId:int}/disciplinas")]
    public async Task<ActionResult<int>> CriarDisciplina(int cursoEadId, [FromBody] CriarDisciplinaEadRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CriarDisciplinaEadCommand(cursoEadId, body.Nome, body.Ordem), cancellationToken);
        return Ok(id);
    }

    [HttpPost("disciplinas/{disciplinaEadId:int}/conteudos")]
    public async Task<ActionResult<int>> CriarConteudo(int disciplinaEadId, [FromBody] CriarConteudoRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CriarConteudoCommand(
            disciplinaEadId,
            body.Titulo,
            body.Tipo,
            body.Ordem,
            body.UrlVideo,
            body.UrlSlides,
            body.ConteudoTexto,
            body.DuracaoSegundos), cancellationToken);
        return Ok(id);
    }

    [HttpPost("cursos/{cursoEadId:int}/dependencias")]
    public async Task<ActionResult<int>> DefinirDependencia(int cursoEadId, [FromBody] DefinirDependenciaRequest body, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new DefinirDependenciaCommand(cursoEadId, body.Tipo, body.OrigemId, body.DestinoId), cancellationToken);
        return Ok(id);
    }
}

public sealed class CriarCursoEadRequest
{
    public int CursoAcademicoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public bool Sequencial { get; set; }
}

public sealed class CriarDisciplinaEadRequest
{
    public string Nome { get; set; } = string.Empty;
    public int Ordem { get; set; }
}

public sealed class CriarConteudoRequest
{
    public string Titulo { get; set; } = string.Empty;
    public TipoConteudo Tipo { get; set; }
    public int Ordem { get; set; }
    public string? UrlVideo { get; set; }
    public string? UrlSlides { get; set; }
    public string? ConteudoTexto { get; set; }
    public int? DuracaoSegundos { get; set; }
}

public sealed class DefinirDependenciaRequest
{
    public TipoDependencia Tipo { get; set; }
    public int OrigemId { get; set; }
    public int DestinoId { get; set; }
}
