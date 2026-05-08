using Microsoft.Extensions.Options;
using MongoDB.Driver;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Infrastructure.Persistence.Mongo;

public sealed class ForumMongoRepository : IForumRepository
{
    private readonly IMongoCollection<ForumDoc> _col;

    public ForumMongoRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _col = db.GetCollection<ForumDoc>(options.Value.ForumCollection);
    }

    public async Task AdicionarRespostaAsync(string forumDocumentId, ForumRespostaDto resposta, CancellationToken cancellationToken = default)
    {
        var update = Builders<ForumDoc>.Update.Push(x => x.Respostas, new ForumRespostaDoc
        {
            AlunoId = resposta.AlunoId,
            Mensagem = resposta.Mensagem,
            CriadoEm = resposta.CriadoEm
        });

        await _col.UpdateOneAsync(x => x.Id == forumDocumentId, update, cancellationToken: cancellationToken);
    }

    public async Task InserirAsync(ForumMensagemDto mensagem, CancellationToken cancellationToken = default)
    {
        var doc = new ForumDoc
        {
            Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
            Tipo = mensagem.Tipo,
            ReferenciaId = mensagem.ReferenciaId,
            AlunoId = mensagem.AlunoId,
            Mensagem = mensagem.Mensagem,
            CriadoEm = mensagem.CriadoEm,
            Respostas = mensagem.Respostas.Select(r => new ForumRespostaDoc
            {
                AlunoId = r.AlunoId,
                Mensagem = r.Mensagem,
                CriadoEm = r.CriadoEm
            }).ToList()
        };

        await _col.InsertOneAsync(doc, cancellationToken: cancellationToken);
        mensagem.Id = doc.Id;
    }

    public async Task<IReadOnlyList<ForumMensagemDto>> ListarPorReferenciaAsync(ForumTipoReferencia tipo, int referenciaId, CancellationToken cancellationToken = default)
    {
        var items = await _col.Find(x => x.Tipo == tipo && x.ReferenciaId == referenciaId)
            .SortByDescending(x => x.CriadoEm)
            .ToListAsync(cancellationToken);

        return items.Select(x => new ForumMensagemDto
        {
            Id = x.Id,
            Tipo = x.Tipo,
            ReferenciaId = x.ReferenciaId,
            AlunoId = x.AlunoId,
            Mensagem = x.Mensagem,
            CriadoEm = x.CriadoEm,
            Respostas = x.Respostas.Select(r => new ForumRespostaDto
            {
                AlunoId = r.AlunoId,
                Mensagem = r.Mensagem,
                CriadoEm = r.CriadoEm
            }).ToList()
        }).ToList();
    }

    private sealed class ForumDoc
    {
        public string Id { get; set; } = string.Empty;
        public ForumTipoReferencia Tipo { get; set; }
        public int ReferenciaId { get; set; }
        public int AlunoId { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public List<ForumRespostaDoc> Respostas { get; set; } = new();
    }

    private sealed class ForumRespostaDoc
    {
        public int AlunoId { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}
