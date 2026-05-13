using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Conteudos.Commands.MarcarConteudoConcluido;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("cursos")]
[Authorize(Roles = EadAuthRoles.AlunoOuProfessor)]
public sealed class CursoConteudosController : ControllerBase
{
    private readonly ISender _mediator;

    public CursoConteudosController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{cursoId:int}/conteudos/{conteudoId:int}/concluir")]
    public async Task<IActionResult> Concluir(int cursoId, int conteudoId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new MarcarConteudoConcluidoCommand(cursoId, conteudoId), cancellationToken);
        return NoContent();
    }
}
