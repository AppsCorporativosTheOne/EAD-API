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
            AutorLogin = resposta.AutorLogin,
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
            AutorLogin = mensagem.AutorLogin,
            Mensagem = mensagem.Mensagem,
            CriadoEm = mensagem.CriadoEm,
            Respostas = mensagem.Respostas.Select(r => new ForumRespostaDoc
            {
                AlunoId = r.AlunoId,
                AutorLogin = r.AutorLogin,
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

        return items.Select(MapDoc).ToList();
    }

    public async Task<ForumMensagemDto?> ObterPorIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        var x = await _col.Find(d => d.Id == id).FirstOrDefaultAsync(cancellationToken);
        return x is null ? null : MapDoc(x);
    }

    public async Task<IReadOnlyList<ForumMensagemDto>> ListarMinhasInteracoesAsync(
        int? estudanteId,
        string? loginEmail,
        int limite,
        CancellationToken cancellationToken = default)
    {
        var cap = Math.Clamp(limite, 1, 200);
        var parts = new List<FilterDefinition<ForumDoc>>();

        if (estudanteId is > 0)
        {
            var sid = estudanteId.Value;
            parts.Add(Builders<ForumDoc>.Filter.Eq(x => x.AlunoId, sid));
            parts.Add(Builders<ForumDoc>.Filter.ElemMatch(x => x.Respostas, r => r.AlunoId == sid));
        }

        if (!string.IsNullOrWhiteSpace(loginEmail))
        {
            var em = loginEmail.Trim();
            parts.Add(Builders<ForumDoc>.Filter.Eq(x => x.AutorLogin, em));
            parts.Add(Builders<ForumDoc>.Filter.ElemMatch(x => x.Respostas, r => r.AutorLogin == em));
        }

        if (parts.Count == 0)
            return Array.Empty<ForumMensagemDto>();

        var filter = Builders<ForumDoc>.Filter.Or(parts);
        var items = await _col.Find(filter).SortByDescending(x => x.CriadoEm).Limit(cap).ToListAsync(cancellationToken);
        return items.Select(MapDoc).ToList();
    }

    private static ForumMensagemDto MapDoc(ForumDoc x) =>
        new()
        {
            Id = x.Id,
            Tipo = x.Tipo,
            ReferenciaId = x.ReferenciaId,
            AlunoId = x.AlunoId,
            AutorLogin = x.AutorLogin,
            Mensagem = x.Mensagem,
            CriadoEm = x.CriadoEm,
            Respostas = x.Respostas.Select(r => new ForumRespostaDto
            {
                AlunoId = r.AlunoId,
                AutorLogin = r.AutorLogin,
                Mensagem = r.Mensagem,
                CriadoEm = r.CriadoEm
            }).ToList()
        };

    [MongoDB.Bson.Serialization.Attributes.BsonIgnoreExtraElements]
    private sealed class ForumDoc
    {
        public string Id { get; set; } = string.Empty;

        public ForumTipoReferencia Tipo { get; set; }
        public int ReferenciaId { get; set; }
        public int AlunoId { get; set; }
        public string? AutorLogin { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public List<ForumRespostaDoc> Respostas { get; set; } = new();
    }

    private sealed class ForumRespostaDoc
    {
        public int AlunoId { get; set; }
        public string? AutorLogin { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}
