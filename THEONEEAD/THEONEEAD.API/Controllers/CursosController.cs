using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Cursos.Queries.ListarCursosDoAluno;
using THEONEEAD.Application.Features.Cursos.Queries.ObterCursoPorId;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("cursos")]
[Authorize(Roles = EadAuthRoles.AlunoOuProfessor)]
public sealed class CursosController : ControllerBase
{
    private readonly ISender _mediator;

    public CursosController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListarCursosDoAlunoQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObterCursoPorIdQuery(id), cancellationToken);
        return Ok(result);
    }
}
