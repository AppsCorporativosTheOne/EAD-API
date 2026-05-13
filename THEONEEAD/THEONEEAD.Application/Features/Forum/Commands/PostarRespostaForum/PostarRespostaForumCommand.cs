using FluentValidation;
using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Forum.Commands.PostarRespostaForum;

public sealed record PostarRespostaForumCommand(string ThreadId, string Mensagem) : IRequest<Unit>;

public sealed class PostarRespostaForumCommandValidator : AbstractValidator<PostarRespostaForumCommand>
{
    public PostarRespostaForumCommandValidator()
    {
        RuleFor(x => x.ThreadId).NotEmpty();
        RuleFor(x => x.Mensagem).NotEmpty().MaximumLength(8000);
    }
}

public sealed class PostarRespostaForumCommandHandler : IRequestHandler<PostarRespostaForumCommand, Unit>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IForumRepository _forum;

    public PostarRespostaForumCommandHandler(ICurrentUserService currentUser, IForumRepository forum)
    {
        _currentUser = currentUser;
        _forum = forum;
    }

    public async Task<Unit> Handle(PostarRespostaForumCommand request, CancellationToken cancellationToken)
    {
        var thread = await _forum.ObterPorIdAsync(request.ThreadId, cancellationToken)
                     ?? throw new NotFoundException("Tópico do fórum não encontrado.");

        var (alunoId, autorLogin) = ResolverAutor(_currentUser);

        await _forum.AdicionarRespostaAsync(
            request.ThreadId,
            new ForumRespostaDto
            {
                AlunoId = alunoId,
                AutorLogin = autorLogin,
                Mensagem = request.Mensagem.Trim(),
                CriadoEm = DateTime.UtcNow
            },
            cancellationToken);

        return Unit.Value;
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
