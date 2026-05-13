using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Admin.Commands.CriarConteudo;
using THEONEEAD.Application.Features.Admin.Commands.CriarCursoEad;
using THEONEEAD.Application.Features.Admin.Commands.AlterarStatusUsuarioEad;
using THEONEEAD.Application.Features.Admin.Commands.AtualizarUsuarioEad;
using THEONEEAD.Application.Features.Admin.Commands.CriarDisciplinaEad;
using THEONEEAD.Application.Features.Admin.Commands.DefinirDependencia;
using THEONEEAD.Application.Features.Admin.Queries.ListarCursosEadAdmin;
using THEONEEAD.Application.Features.Admin.Queries.ListarUsuariosEad;
using THEONEEAD.Application.Features.Admin.Queries.ObterCursoEadParaAdmin;
using THEONEEAD.Application.Features.Cobrancas.Commands.CriarCobrancas;
using THEONEEAD.Application.Features.Cobrancas.Commands.MarcarCobrancaPaga;
using THEONEEAD.Application.Features.Cobrancas.Queries.ListarCobrancasAdmin;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = EadAuthRoles.Administrador)]
public sealed class AdminController : ControllerBase
{
    private readonly ISender _mediator;

    public AdminController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("cursos")]
    public async Task<IActionResult> ListarCursos(CancellationToken cancellationToken)
    {
        var list = await _mediator.Send(new ListarCursosEadAdminQuery(), cancellationToken);
        return Ok(list);
    }

    [HttpGet("cursos/{cursoEadId:int}/detalhe")]
    public async Task<IActionResult> ObterDetalhe(int cursoEadId, CancellationToken cancellationToken)
    {
        var dto = await _mediator.Send(new ObterCursoEadParaAdminQuery(cursoEadId), cancellationToken);
        return Ok(dto);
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

    [HttpGet("usuarios-ead")]
    public async Task<ActionResult<ListarUsuariosEadResult>> ListarUsuariosEad(
        [FromQuery] string? busca,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new ListarUsuariosEadQuery(busca, pagina, tamanhoPagina), cancellationToken);
        return Ok(result);
    }

    [HttpPatch("usuarios-ead/{id:int}")]
    public async Task<IActionResult> AtualizarUsuarioEad(int id, [FromBody] AtualizarUsuarioEadRequest body, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new AtualizarUsuarioEadCommand(id, body.Login, body.Perfil), cancellationToken);
            return NoContent();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = string.Join(" ", ex.Errors.Select(e => e.ErrorMessage)) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("cobrancas")]
    public async Task<IActionResult> ListarCobrancas(
        [FromQuery] int? estudanteId,
        [FromQuery] int? cursoAcademicoId,
        CancellationToken cancellationToken)
    {
        var list = await _mediator.Send(new ListarCobrancasAdminQuery(estudanteId, cursoAcademicoId), cancellationToken);
        return Ok(list);
    }

    [HttpPost("cobrancas")]
    public async Task<IActionResult> CriarCobrancas([FromBody] CriarCobrancasRequest body, CancellationToken cancellationToken)
    {
        try
        {
            var ids = await _mediator.Send(
                new CriarCobrancasCommand(
                    body.EstudanteId,
                    body.CursoAcademicoId,
                    body.Tipo.Trim().ToLowerInvariant(),
                    body.Titulo,
                    body.ValorCentavos,
                    body.DataVencimento,
                    body.DataInicioCobranca,
                    body.DataFimRecorrencia),
                cancellationToken);
            return Ok(new { ids });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = string.Join(" ", ex.Errors.Select(e => e.ErrorMessage)) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("cobrancas/{parcelaId:long}/pago")]
    public async Task<IActionResult> MarcarCobrancaPaga(long parcelaId, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new MarcarCobrancaPagaCommand(parcelaId), cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("usuarios-ead/{id:int}/status")]
    public async Task<IActionResult> AlterarStatusUsuarioEad(int id, [FromBody] AlterarStatusUsuarioEadRequest body, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new AlterarStatusUsuarioEadCommand(id, body.Ativo), cancellationToken);
            return NoContent();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = string.Join(" ", ex.Errors.Select(e => e.ErrorMessage)) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public sealed class AtualizarUsuarioEadRequest
{
    public string Login { get; set; } = string.Empty;
    public byte Perfil { get; set; }
}

public sealed class AlterarStatusUsuarioEadRequest
{
    public bool Ativo { get; set; }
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

public sealed class CriarCobrancasRequest
{
    public int EstudanteId { get; set; }
    public int CursoAcademicoId { get; set; }
    /// <summary>"unica" ou "recorrente".</summary>
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public long? ValorCentavos { get; set; }
    public DateTime? DataVencimento { get; set; }
    public DateTime? DataInicioCobranca { get; set; }
    public DateTime? DataFimRecorrencia { get; set; }
}
