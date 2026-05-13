using MediatR;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Calendario.Commands.ExcluirCalendarioEvento;

public sealed record ExcluirCalendarioEventoCommand(string Id) : IRequest<bool>;

public sealed class ExcluirCalendarioEventoCommandHandler : IRequestHandler<ExcluirCalendarioEventoCommand, bool>
{
    private readonly ICalendarioEventosRepository _repo;

    public ExcluirCalendarioEventoCommandHandler(ICalendarioEventosRepository repo)
    {
        _repo = repo;
    }

    public Task<bool> Handle(ExcluirCalendarioEventoCommand request, CancellationToken cancellationToken) =>
        _repo.ExcluirAsync(request.Id, cancellationToken);
}
