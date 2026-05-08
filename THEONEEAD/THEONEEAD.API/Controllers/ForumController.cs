using MediatR;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Features.Forum.Commands.PostarForum;
using THEONEEAD.Application.Features.Forum.Queries.ListarForum;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("forum")]
public sealed class ForumController : ControllerBase
{
    private readonly ISender _mediator;

    public ForumController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{tipo}/{id:int}")]
    public async Task<IActionResult> Listar(string tipo, int id, CancellationToken cancellationToken)
    {
        var t = ParseTipo(tipo);
        var result = await _mediator.Send(new ListarForumQuery(t, id), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{tipo}/{id:int}")]
    public async Task<IActionResult> Postar(string tipo, int id, [FromBody] PostarForumBody body, CancellationToken cancellationToken)
    {
        var t = ParseTipo(tipo);
        var forumId = await _mediator.Send(new PostarForumCommand(t, id, body.Mensagem), cancellationToken);
        return Ok(new { id = forumId });
    }

    private static ForumTipoReferencia ParseTipo(string tipo)
    {
        return tipo.ToLowerInvariant() switch
        {
            "disciplina" => ForumTipoReferencia.Disciplina,
            "conteudo" => ForumTipoReferencia.Conteudo,
            _ => throw new InvalidOperationException("Tipo de fórum deve ser disciplina ou conteudo.")
        };
    }
}

public sealed class PostarForumBody
{
    public string Mensagem { get; set; } = string.Empty;
}
