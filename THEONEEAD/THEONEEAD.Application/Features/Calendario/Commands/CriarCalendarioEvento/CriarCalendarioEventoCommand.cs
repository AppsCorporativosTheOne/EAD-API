using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Calendario;
using THEONEEAD.Application.Features.Calendario.Dtos;

namespace THEONEEAD.Application.Features.Calendario.Commands.CriarCalendarioEvento;

public sealed record CriarCalendarioEventoCommand(
    string Title,
    string StartIso,
    string? EndIso,
    bool AllDay,
    string? BackgroundColor,
    string? BorderColor,
    string? TextColor) : IRequest<string>;

public sealed class CriarCalendarioEventoCommandHandler : IRequestHandler<CriarCalendarioEventoCommand, string>
{
    private readonly ICalendarioEventosRepository _repo;

    public CriarCalendarioEventoCommandHandler(ICalendarioEventosRepository repo)
    {
        _repo = repo;
    }

    public async Task<string> Handle(CriarCalendarioEventoCommand request, CancellationToken cancellationToken)
    {
        var start = CalendarioIso.ParaUtc(request.StartIso);
        DateTime? end = string.IsNullOrWhiteSpace(request.EndIso) ? null : CalendarioIso.ParaUtc(request.EndIso!);

        if (!request.AllDay && end is null)
            end = start.AddHours(1);

        var dto = new FullCalendarEventoPersistencia
        {
            Title = request.Title.Trim(),
            StartUtc = start,
            EndUtc = end,
            AllDay = request.AllDay,
            BackgroundColor = request.BackgroundColor,
            BorderColor = request.BorderColor,
            TextColor = request.TextColor
        };

        return await _repo.CriarAsync(dto, cancellationToken);
    }
}
