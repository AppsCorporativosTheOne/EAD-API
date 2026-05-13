using FluentValidation;
using MediatR;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Admin.Commands.AtualizarUsuarioEad;

public sealed record AtualizarUsuarioEadCommand(int Id, string Login, byte Perfil) : IRequest;

public sealed class AtualizarUsuarioEadCommandValidator : AbstractValidator<AtualizarUsuarioEadCommand>
{
    public AtualizarUsuarioEadCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Login).NotEmpty().MaximumLength(150).EmailAddress();
        RuleFor(x => x.Perfil)
            .Must(p => p is EadPerfilCodigos.Professor or EadPerfilCodigos.Aluno or EadPerfilCodigos.Administrador)
            .WithMessage("Perfil inválido.");
    }
}

public sealed class AtualizarUsuarioEadCommandHandler : IRequestHandler<AtualizarUsuarioEadCommand>
{
    private readonly IUsuarioEadAdminRepository _repo;
    private readonly IUnitOfWork _uow;

    public AtualizarUsuarioEadCommandHandler(IUsuarioEadAdminRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task Handle(AtualizarUsuarioEadCommand request, CancellationToken cancellationToken)
    {
        var loginNorm = request.Login.Trim().ToLowerInvariant();
        if (await _repo.ExisteOutroComLoginAsync(request.Id, loginNorm, cancellationToken))
            throw new InvalidOperationException("Já existe outro usuário com este e-mail.");

        var ok = await _repo.AtualizarLoginPerfilAsync(request.Id, loginNorm, request.Perfil, cancellationToken);
        if (!ok)
            throw new InvalidOperationException("Usuário não encontrado.");

        await _uow.SalvarAsync(cancellationToken);
    }
}
