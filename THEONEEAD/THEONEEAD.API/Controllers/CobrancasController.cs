using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Cobrancas.Queries.ListarMinhasCobrancas;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("cobrancas")]
[Authorize(Roles = EadAuthRoles.Aluno)]
public sealed class CobrancasController : ControllerBase
{
    private readonly ISender _mediator;

    public CobrancasController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("minhas")]
    public async Task<IActionResult> ListarMinhas(CancellationToken cancellationToken)
    {
        var list = await _mediator.Send(new ListarMinhasCobrancasQuery(), cancellationToken);
        return Ok(list);
    }
}
