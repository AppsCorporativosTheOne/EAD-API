using Microsoft.Extensions.Options;
using MongoDB.Driver;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Calendario.Dtos;

namespace THEONEEAD.Infrastructure.Persistence.Mongo;

public sealed class CalendarioEventosMongoRepository : ICalendarioEventosRepository
{
    private readonly IMongoCollection<CalendarioEventoDoc> _col;

    public CalendarioEventosMongoRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _col = db.GetCollection<CalendarioEventoDoc>(options.Value.CalendarioEventosCollection);
    }

    public async Task<IReadOnlyList<FullCalendarEventDto>> ListarNoIntervaloAsync(
        DateTime inicioUtc,
        DateTime fimUtc,
        bool somenteInstitucional,
        int? estudanteId,
        CancellationToken cancellationToken = default)
    {
        var inicio = DateTime.SpecifyKind(inicioUtc, DateTimeKind.Utc);
        var fim = DateTime.SpecifyKind(fimUtc, DateTimeKind.Utc);

        var builder = Builders<CalendarioEventoDoc>.Filter;
        var comFim = builder.And(
            builder.Ne(x => x.EndUtc, null),
            builder.Lt(x => x.StartUtc, fim),
            builder.Gt(x => x.EndUtc!, inicio));
        var semFim = builder.And(
            builder.Eq(x => x.EndUtc, null),
            builder.Gte(x => x.StartUtc, inicio),
            builder.Lt(x => x.StartUtc, fim));
        var intervalo = builder.Or(comFim, semFim);

        var escopo = FiltroVisibilidade(builder, somenteInstitucional, estudanteId);
        var filter = builder.And(intervalo, escopo);

        var items = await _col.Find(filter).SortBy(x => x.StartUtc).ToListAsync(cancellationToken);
        return items.Select(Map).ToList();
    }

    private static FilterDefinition<CalendarioEventoDoc> FiltroVisibilidade(
        FilterDefinitionBuilder<CalendarioEventoDoc> builder,
        bool somenteInstitucional,
        int? estudanteId)
    {
        var semEstudante = builder.Or(
            builder.Exists(x => x.EstudanteId, false),
            builder.Eq(x => x.EstudanteId, null));

        if (somenteInstitucional)
            return semEstudante;

        if (estudanteId is { } eid)
        {
            var pessoal = builder.Eq(x => x.EstudanteId, eid);
            return builder.Or(semEstudante, pessoal);
        }

        return semEstudante;
    }

    public async Task<string> CriarAsync(FullCalendarEventoPersistencia dto, CancellationToken cancellationToken = default)
    {
        var id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        var start = DateTime.SpecifyKind(dto.StartUtc, DateTimeKind.Utc);
        DateTime? end = dto.EndUtc is { } e ? DateTime.SpecifyKind(e, DateTimeKind.Utc) : null;

        var doc = new CalendarioEventoDoc
        {
            Id = id,
            Title = dto.Title,
            StartUtc = start,
            EndUtc = end,
            AllDay = dto.AllDay,
            BackgroundColor = dto.BackgroundColor,
            BorderColor = dto.BorderColor,
            TextColor = dto.TextColor,
            EstudanteId = dto.EstudanteIdDestino,
        };

        await _col.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return id;
    }

    public async Task<bool> AtualizarAsync(string id, FullCalendarEventoAtualizacao dto, CancellationToken cancellationToken = default)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return false;

        var updates = new List<UpdateDefinition<CalendarioEventoDoc>>();
        if (dto.Title is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.Title, dto.Title));
        if (dto.StartUtc is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.StartUtc, DateTime.SpecifyKind(dto.StartUtc.Value, DateTimeKind.Utc)));
        if (dto.EndUtc is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.EndUtc, DateTime.SpecifyKind(dto.EndUtc.Value, DateTimeKind.Utc)));

        if (dto.AllDay is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.AllDay, dto.AllDay.Value));
        if (dto.BackgroundColor is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.BackgroundColor, dto.BackgroundColor));
        if (dto.BorderColor is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.BorderColor, dto.BorderColor));
        if (dto.TextColor is not null)
            updates.Add(Builders<CalendarioEventoDoc>.Update.Set(x => x.TextColor, dto.TextColor));

        if (updates.Count == 0)
            return await _col.Find(x => x.Id == id).AnyAsync(cancellationToken);

        var combined = Builders<CalendarioEventoDoc>.Update.Combine(updates);
        var res = await _col.UpdateOneAsync(x => x.Id == id, combined, cancellationToken: cancellationToken);
        return res.MatchedCount > 0;
    }

    public async Task<bool> ExcluirAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return false;

        var res = await _col.DeleteOneAsync(x => x.Id == id, cancellationToken);
        return res.DeletedCount > 0;
    }

    private static FullCalendarEventDto Map(CalendarioEventoDoc x)
    {
        var startIso = DateTime.SpecifyKind(x.StartUtc, DateTimeKind.Utc).ToString("o");
        var endIso = x.EndUtc is { } en ? DateTime.SpecifyKind(en, DateTimeKind.Utc).ToString("o") : null;

        return new FullCalendarEventDto
        {
            Id = x.Id,
            Title = x.Title,
            Start = startIso,
            End = endIso,
            AllDay = x.AllDay,
            BackgroundColor = x.BackgroundColor,
            BorderColor = x.BorderColor,
            TextColor = x.TextColor,
        };
    }

    private sealed class CalendarioEventoDoc
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
        public DateTime StartUtc { get; set; }
        public DateTime? EndUtc { get; set; }
        public bool AllDay { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }
        public string? TextColor { get; set; }

        /// <summary>Null = evento institucional (visível conforme regra de calendário).</summary>
        public int? EstudanteId { get; set; }
    }
}
