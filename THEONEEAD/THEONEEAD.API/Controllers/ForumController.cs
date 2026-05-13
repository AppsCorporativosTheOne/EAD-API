using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Features.Forum.Commands.PostarForum;
using THEONEEAD.Application.Features.Forum.Commands.PostarRespostaForum;
using THEONEEAD.Application.Features.Forum.Queries.ListarForum;
using THEONEEAD.Application.Features.Forum.Queries.ListarMinhasInteracoesForum;
using THEONEEAD.Application.Features.Forum.Queries.ObterContextoForumConteudo;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("forum")]
[Authorize(Roles = EadAuthRoles.TodosEadAutenticados)]
public sealed class ForumController : ControllerBase
{
    private readonly ISender _mediator;

    public ForumController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("minhas-interacoes")]
    public async Task<IActionResult> MinhasInteracoes([FromQuery] int limite = 50, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new ListarMinhasInteracoesForumQuery(limite), cancellationToken);
        return Ok(result);
    }

    [HttpGet("conteudo/{conteudoId:int}/contexto")]
    public async Task<IActionResult> ContextoConteudo(int conteudoId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ObterContextoForumConteudoQuery(conteudoId), cancellationToken);
        return Ok(result);
    }

    [HttpPost("threads/{threadId}/respostas")]
    public async Task<IActionResult> Responder(string threadId, [FromBody] PostarForumBody body, CancellationToken cancellationToken)
    {
        await _mediator.Send(new PostarRespostaForumCommand(threadId, body.Mensagem), cancellationToken);
        return NoContent();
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
