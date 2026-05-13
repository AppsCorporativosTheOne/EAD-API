using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Calendario;
using THEONEEAD.Application.Features.Calendario.Dtos;

namespace THEONEEAD.Application.Features.Calendario.Commands.AtualizarCalendarioEvento;

public sealed record AtualizarCalendarioEventoCommand(
    string Id,
    string? Title,
    string? StartIso,
    string? EndIso,
    bool? AllDay,
    string? BackgroundColor,
    string? BorderColor,
    string? TextColor) : IRequest<bool>;

public sealed class AtualizarCalendarioEventoCommandHandler : IRequestHandler<AtualizarCalendarioEventoCommand, bool>
{
    private readonly ICalendarioEventosRepository _repo;

    public AtualizarCalendarioEventoCommandHandler(ICalendarioEventosRepository repo)
    {
        _repo = repo;
    }

    public Task<bool> Handle(AtualizarCalendarioEventoCommand request, CancellationToken cancellationToken)
    {
        var atual = new FullCalendarEventoAtualizacao
        {
            Title = request.Title,
            StartUtc = string.IsNullOrWhiteSpace(request.StartIso) ? null : CalendarioIso.ParaUtc(request.StartIso!),
            EndUtc = string.IsNullOrWhiteSpace(request.EndIso) ? null : CalendarioIso.ParaUtc(request.EndIso!),
            AllDay = request.AllDay,
            BackgroundColor = request.BackgroundColor,
            BorderColor = request.BorderColor,
            TextColor = request.TextColor
        };

        return _repo.AtualizarAsync(request.Id, atual, cancellationToken);
    }
}
