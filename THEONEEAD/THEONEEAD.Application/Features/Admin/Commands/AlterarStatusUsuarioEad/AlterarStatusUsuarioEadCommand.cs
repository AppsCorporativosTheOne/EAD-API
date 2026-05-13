using FluentValidation;
using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Admin.Commands.AlterarStatusUsuarioEad;

public sealed record AlterarStatusUsuarioEadCommand(int Id, bool Ativo) : IRequest;

public sealed class AlterarStatusUsuarioEadCommandValidator : AbstractValidator<AlterarStatusUsuarioEadCommand>
{
    public AlterarStatusUsuarioEadCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

public sealed class AlterarStatusUsuarioEadCommandHandler : IRequestHandler<AlterarStatusUsuarioEadCommand>
{
    private readonly IUsuarioEadAdminRepository _repo;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _uow;

    public AlterarStatusUsuarioEadCommandHandler(
        IUsuarioEadAdminRepository repo,
        ICurrentUserService currentUser,
        IUnitOfWork uow)
    {
        _repo = repo;
        _currentUser = currentUser;
        _uow = uow;
    }

    public async Task Handle(AlterarStatusUsuarioEadCommand request, CancellationToken cancellationToken)
    {
        var dados = await _repo.ObterLoginPerfilStatusAsync(request.Id, cancellationToken);
        if (dados is null)
            throw new InvalidOperationException("Usuário não encontrado.");

        if (!request.Ativo)
        {
            var meuEmail = (_currentUser.LoginEmail ?? string.Empty).Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(meuEmail) &&
                string.Equals(dados.Value.Login, meuEmail, StringComparison.Ordinal))
                throw new InvalidOperationException("Não é permitido inativar o próprio usuário.");
        }

        var ok = await _repo.AlterarStatusAsync(request.Id, request.Ativo, cancellationToken);
        if (!ok)
            throw new InvalidOperationException("Usuário não encontrado.");

        await _uow.SalvarAsync(cancellationToken);
    }
}
