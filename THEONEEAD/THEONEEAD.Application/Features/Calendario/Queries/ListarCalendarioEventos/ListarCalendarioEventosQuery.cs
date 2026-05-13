using MediatR;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Calendario;
using THEONEEAD.Application.Features.Calendario.Dtos;

namespace THEONEEAD.Application.Features.Calendario.Queries.ListarCalendarioEventos;

public sealed record ListarCalendarioEventosQuery(string StartIso, string EndIso) : IRequest<IReadOnlyList<FullCalendarEventDto>>;

public sealed class ListarCalendarioEventosQueryHandler : IRequestHandler<ListarCalendarioEventosQuery, IReadOnlyList<FullCalendarEventDto>>
{
    private readonly ICalendarioEventosRepository _repo;
    private readonly ICurrentUserService _currentUser;

    public ListarCalendarioEventosQueryHandler(ICalendarioEventosRepository repo, ICurrentUserService currentUser)
    {
        _repo = repo;
        _currentUser = currentUser;
    }

    public Task<IReadOnlyList<FullCalendarEventDto>> Handle(ListarCalendarioEventosQuery request, CancellationToken cancellationToken)
    {
        var inicio = CalendarioIso.ParaUtc(request.StartIso);
        var fim = CalendarioIso.ParaUtc(request.EndIso);

        var isAdmin = string.Equals(_currentUser.EadRole, EadAuthRoles.Administrador, StringComparison.OrdinalIgnoreCase);
        return _repo.ListarNoIntervaloAsync(inicio, fim, isAdmin, _currentUser.EstudanteId, cancellationToken);
    }
}
