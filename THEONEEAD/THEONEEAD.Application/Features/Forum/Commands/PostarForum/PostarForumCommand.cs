using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Forum.Commands.PostarForum;

public sealed record PostarForumCommand(ForumTipoReferencia Tipo, int ReferenciaId, string Mensagem) : IRequest<string>;

public sealed class PostarForumCommandHandler : IRequestHandler<PostarForumCommand, string>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IForumRepository _forum;

    public PostarForumCommandHandler(ICurrentUserService currentUser, IForumRepository forum)
    {
        _currentUser = currentUser;
        _forum = forum;
    }

    public async Task<string> Handle(PostarForumCommand request, CancellationToken cancellationToken)
    {
        var (alunoId, autorLogin) = ResolverAutor(_currentUser);

        var doc = new ForumMensagemDto
        {
            Tipo = request.Tipo,
            ReferenciaId = request.ReferenciaId,
            AlunoId = alunoId,
            AutorLogin = autorLogin,
            Mensagem = request.Mensagem.Trim(),
            CriadoEm = DateTime.UtcNow,
            Respostas = new List<ForumRespostaDto>()
        };

        await _forum.InserirAsync(doc, cancellationToken);
        return doc.Id ?? string.Empty;
    }

    private static (int AlunoId, string? AutorLogin) ResolverAutor(ICurrentUserService u)
    {
        if (u.EstudanteId is { } id && id > 0)
            return (id, null);

        if (!string.IsNullOrWhiteSpace(u.LoginEmail))
            return (0, u.LoginEmail.Trim());

        throw new InvalidOperationException("Usuário não identificado para o fórum.");
    }
}
