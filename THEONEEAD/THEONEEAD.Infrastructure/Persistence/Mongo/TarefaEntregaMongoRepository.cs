using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Infrastructure.Persistence.Mongo;

public sealed class TarefaEntregaMongoRepository : ITarefaEntregaRepository
{
    private readonly IMongoCollection<TarefaEntregaDoc> _col;

    public TarefaEntregaMongoRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _col = db.GetCollection<TarefaEntregaDoc>(options.Value.TarefaEntregaCollection);
    }

    public async Task RegistrarEntregaAsync(TarefaEntregaDto entrega, CancellationToken cancellationToken = default)
    {
        var doc = new TarefaEntregaDoc
        {
            EstudanteId = entrega.EstudanteId,
            ConteudoId = entrega.ConteudoId,
            CursoAcademicoId = entrega.CursoAcademicoId,
            Observacao = entrega.Observacao,
            UrlArquivo = entrega.UrlArquivo,
            EntregueEm = entrega.EntregueEm,
            PendenteCorrecao = true
        };

        await _col.InsertOneAsync(doc, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<TarefaEntregaDto>> ListarPendentesAvaliacaoAsync(int estudanteId, CancellationToken cancellationToken = default)
    {
        var f = Builders<TarefaEntregaDoc>.Filter.And(
            Builders<TarefaEntregaDoc>.Filter.Eq(x => x.EstudanteId, estudanteId),
            Builders<TarefaEntregaDoc>.Filter.Ne(x => x.PendenteCorrecao, false));

        var items = await _col.Find(f).SortByDescending(x => x.EntregueEm).ToListAsync(cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<TarefaEntregaDto>> ListarEntregasParaCorrecaoAsync(
        bool? apenasPendentes,
        int? cursoAcademicoId,
        int? conteudoId,
        int? estudanteId,
        int limite,
        CancellationToken cancellationToken = default)
    {
        var q = Builders<TarefaEntregaDoc>.Filter.Empty;
        if (cursoAcademicoId is { } ca)
            q &= Builders<TarefaEntregaDoc>.Filter.Eq(x => x.CursoAcademicoId, ca);
        if (conteudoId is { } co)
            q &= Builders<TarefaEntregaDoc>.Filter.Eq(x => x.ConteudoId, co);
        if (estudanteId is { } es)
            q &= Builders<TarefaEntregaDoc>.Filter.Eq(x => x.EstudanteId, es);
        if (apenasPendentes == true)
            q &= Builders<TarefaEntregaDoc>.Filter.Ne(x => x.PendenteCorrecao, false);
        else if (apenasPendentes == false)
            q &= Builders<TarefaEntregaDoc>.Filter.Eq(x => x.PendenteCorrecao, false);

        var cap = Math.Clamp(limite, 1, 500);
        var items = await _col.Find(q).SortByDescending(x => x.EntregueEm).Limit(cap).ToListAsync(cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<TarefaEntregaDto?> ObterEntregaPorIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid))
            return null;

        var x = await _col.Find(e => e.Id == oid).FirstOrDefaultAsync(cancellationToken);
        return x is null ? null : Map(x);
    }

    public async Task<bool> AvaliarEntregaAsync(
        string id,
        decimal nota,
        string? comentarioCorrecao,
        string avaliadorLogin,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid))
            return false;

        var update = Builders<TarefaEntregaDoc>.Update
            .Set(x => x.Nota, nota)
            .Set(x => x.ComentarioCorrecao, comentarioCorrecao)
            .Set(x => x.AvaliadoEm, DateTime.UtcNow)
            .Set(x => x.AvaliadoPor, avaliadorLogin)
            .Set(x => x.PendenteCorrecao, false);

        var res = await _col.UpdateOneAsync(x => x.Id == oid, update, cancellationToken: cancellationToken);
        return res.MatchedCount > 0;
    }

    private static TarefaEntregaDto Map(TarefaEntregaDoc x) =>
        new()
        {
            Id = x.Id.ToString(),
            EstudanteId = x.EstudanteId,
            ConteudoId = x.ConteudoId,
            CursoAcademicoId = x.CursoAcademicoId,
            Observacao = x.Observacao,
            UrlArquivo = x.UrlArquivo,
            EntregueEm = x.EntregueEm,
            PendenteCorrecao = x.PendenteCorrecao,
            Nota = x.Nota,
            ComentarioCorrecao = x.ComentarioCorrecao,
            AvaliadoEm = x.AvaliadoEm,
            AvaliadoPor = x.AvaliadoPor
        };

    [BsonIgnoreExtraElements]
    private sealed class TarefaEntregaDoc
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public int EstudanteId { get; set; }
        public int ConteudoId { get; set; }
        public int CursoAcademicoId { get; set; }
        public string? Observacao { get; set; }
        public string? UrlArquivo { get; set; }
        public DateTime EntregueEm { get; set; }

        /// <summary><see langword="null"/> ou diferente de <see langword="false"/> = pendente.</summary>
        public bool? PendenteCorrecao { get; set; }

        public decimal? Nota { get; set; }
        public string? ComentarioCorrecao { get; set; }
        public DateTime? AvaliadoEm { get; set; }
        public string? AvaliadoPor { get; set; }
    }
}
