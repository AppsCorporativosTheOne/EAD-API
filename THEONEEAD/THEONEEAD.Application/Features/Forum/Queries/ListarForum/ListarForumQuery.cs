using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Forum.Queries.ListarForum;

public sealed record ListarForumQuery(ForumTipoReferencia Tipo, int ReferenciaId) : IRequest<IReadOnlyList<ForumThreadDto>>;

public sealed class ForumThreadDto
{
    public string? Id { get; init; }
    public string Tipo { get; init; } = string.Empty;
    public int ReferenciaId { get; init; }
    public int AlunoId { get; init; }
    public string? AutorLogin { get; init; }
    public string Mensagem { get; init; } = string.Empty;
    public DateTime CriadoEm { get; init; }
    public IReadOnlyList<ForumRespostaItemDto> Respostas { get; init; } = Array.Empty<ForumRespostaItemDto>();
}

public sealed class ForumRespostaItemDto
{
    public int AlunoId { get; init; }
    public string? AutorLogin { get; init; }
    public string Mensagem { get; init; } = string.Empty;
    public DateTime CriadoEm { get; init; }
}

public sealed class ListarForumQueryHandler : IRequestHandler<ListarForumQuery, IReadOnlyList<ForumThreadDto>>
{
    private readonly IForumRepository _forum;

    public ListarForumQueryHandler(IForumRepository forum)
    {
        _forum = forum;
    }

    public async Task<IReadOnlyList<ForumThreadDto>> Handle(ListarForumQuery request, CancellationToken cancellationToken)
    {
        var items = await _forum.ListarPorReferenciaAsync(request.Tipo, request.ReferenciaId, cancellationToken);
        return items.Select(f => new ForumThreadDto
        {
            Id = f.Id,
            Tipo = f.Tipo.ToString().ToLowerInvariant(),
            ReferenciaId = f.ReferenciaId,
            AlunoId = f.AlunoId,
            AutorLogin = f.AutorLogin,
            Mensagem = f.Mensagem,
            CriadoEm = f.CriadoEm,
            Respostas = f.Respostas.Select(r => new ForumRespostaItemDto
            {
                AlunoId = r.AlunoId,
                AutorLogin = r.AutorLogin,
                Mensagem = r.Mensagem,
                CriadoEm = r.CriadoEm
            }).ToList()
        }).ToList();
    }
}
