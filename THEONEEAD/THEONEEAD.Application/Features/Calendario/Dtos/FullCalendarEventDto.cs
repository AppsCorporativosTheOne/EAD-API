namespace THEONEEAD.Application.Features.Calendario.Dtos;

/// <summary>Modelo alinhado ao <see href="https://fullcalendar.io/docs/event-object">Event Object</see> do FullCalendar (JSON camelCase).</summary>
public sealed class FullCalendarEventDto
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Start { get; init; } = string.Empty;
    public string? End { get; init; }
    public bool AllDay { get; init; }
    public string? BackgroundColor { get; init; }
    public string? BorderColor { get; init; }
    public string? TextColor { get; init; }
}

public sealed class FullCalendarEventoPersistencia
{
    public string Title { get; init; } = string.Empty;
    public DateTime StartUtc { get; init; }
    public DateTime? EndUtc { get; init; }
    public bool AllDay { get; init; }
    public string? BackgroundColor { get; init; }
    public string? BorderColor { get; init; }
    public string? TextColor { get; init; }

    /// <summary>Quando preenchido, o evento só aparece no calendário desse estudante (ex.: vencimento de cobrança).</summary>
    public int? EstudanteIdDestino { get; init; }
}

public sealed class FullCalendarEventoAtualizacao
{
    public string? Title { get; init; }
    public DateTime? StartUtc { get; init; }
    public DateTime? EndUtc { get; init; }
    public bool? AllDay { get; init; }
    public string? BackgroundColor { get; init; }
    public string? BorderColor { get; init; }
    public string? TextColor { get; init; }
}
