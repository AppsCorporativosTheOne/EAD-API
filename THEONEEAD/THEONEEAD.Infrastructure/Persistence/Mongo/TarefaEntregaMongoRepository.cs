using Microsoft.Extensions.Options;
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
            EntregueEm = entrega.EntregueEm
        };

        await _col.InsertOneAsync(doc, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<TarefaEntregaDto>> ListarPendentesAvaliacaoAsync(int estudanteId, CancellationToken cancellationToken = default)
    {
        var items = await _col.Find(x => x.EstudanteId == estudanteId && x.PendenteCorrecao)
            .SortByDescending(x => x.EntregueEm)
            .ToListAsync(cancellationToken);

        return items.Select(x => new TarefaEntregaDto
        {
            EstudanteId = x.EstudanteId,
            ConteudoId = x.ConteudoId,
            CursoAcademicoId = x.CursoAcademicoId,
            Observacao = x.Observacao,
            UrlArquivo = x.UrlArquivo,
            EntregueEm = x.EntregueEm
        }).ToList();
    }

    private sealed class TarefaEntregaDoc
    {
        public int EstudanteId { get; set; }
        public int ConteudoId { get; set; }
        public int CursoAcademicoId { get; set; }
        public string? Observacao { get; set; }
        public string? UrlArquivo { get; set; }
        public DateTime EntregueEm { get; set; }
        public bool PendenteCorrecao { get; set; } = true;
    }
}
