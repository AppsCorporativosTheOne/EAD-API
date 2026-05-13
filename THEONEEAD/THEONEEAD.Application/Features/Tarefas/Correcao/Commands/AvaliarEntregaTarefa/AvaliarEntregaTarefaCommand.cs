using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Tarefas.Correcao.Commands.AvaliarEntregaTarefa;

public sealed record AvaliarEntregaTarefaCommand(string EntregaId, decimal Nota, string? ComentarioCorrecao) : IRequest<Unit>;

public sealed class AvaliarEntregaTarefaCommandHandler : IRequestHandler<AvaliarEntregaTarefaCommand, Unit>
{
    private const decimal NotaMin = 0m;
    private const decimal NotaMax = 10m;

    private readonly ICurrentUserService _currentUser;
    private readonly ITarefaEntregaRepository _entregas;

    public AvaliarEntregaTarefaCommandHandler(ICurrentUserService currentUser, ITarefaEntregaRepository entregas)
    {
        _currentUser = currentUser;
        _entregas = entregas;
    }

    public async Task<Unit> Handle(AvaliarEntregaTarefaCommand request, CancellationToken cancellationToken)
    {
        var login = _currentUser.LoginEmail ?? throw new InvalidOperationException("Usuário sem e-mail de login.");

        if (request.Nota < NotaMin || request.Nota > NotaMax)
            throw new InvalidOperationException($"Nota deve estar entre {NotaMin} e {NotaMax}.");

        var comentario = string.IsNullOrWhiteSpace(request.ComentarioCorrecao)
            ? null
            : request.ComentarioCorrecao.Trim();
        if (comentario is { Length: > 4000 })
            throw new InvalidOperationException("Comentário da correção deve ter no máximo 4000 caracteres.");

        var ok = await _entregas.AvaliarEntregaAsync(request.EntregaId, request.Nota, comentario, login, cancellationToken);
        if (!ok)
            throw new NotFoundException("Entrega não encontrada ou identificador inválido.");

        return Unit.Value;
    }
}
