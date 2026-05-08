using Microsoft.Extensions.Options;
using MongoDB.Driver;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Infrastructure.Persistence.Mongo;

public sealed class ProgressoAlunoMongoRepository : IProgressoAlunoRepository
{
    private readonly IMongoCollection<AlunoCursoProgressoDoc> _col;

    public ProgressoAlunoMongoRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _col = db.GetCollection<AlunoCursoProgressoDoc>(options.Value.ProgressoCollection);
    }

    public async Task<AlunoCursoProgressoDto?> ObterAsync(int estudanteId, int cursoAcademicoId, CancellationToken cancellationToken = default)
    {
        var id = BuildId(estudanteId, cursoAcademicoId);
        var doc = await _col.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : Map(doc);
    }

    public async Task SalvarAsync(AlunoCursoProgressoDto progresso, CancellationToken cancellationToken = default)
    {
        var doc = Map(progresso);
        await _col.ReplaceOneAsync(
            x => x.Id == doc.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public async Task MarcarConteudoConcluidoAsync(int estudanteId, int cursoAcademicoId, int disciplinaEadId, int conteudoId, CancellationToken cancellationToken = default)
    {
        var id = BuildId(estudanteId, cursoAcademicoId);
        var doc = await _col.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);

        if (doc is null)
        {
            doc = new AlunoCursoProgressoDoc
            {
                Id = id,
                AlunoId = estudanteId,
                CursoId = cursoAcademicoId,
                Disciplinas = new List<DisciplinaProgressoDoc>()
            };
        }

        var disc = doc.Disciplinas.FirstOrDefault(d => d.DisciplinaId == disciplinaEadId);
        if (disc is null)
        {
            disc = new DisciplinaProgressoDoc { DisciplinaId = disciplinaEadId, Conteudos = new List<ConteudoProgressoDoc>() };
            doc.Disciplinas.Add(disc);
        }

        var item = disc.Conteudos.FirstOrDefault(c => c.ConteudoId == conteudoId);
        var agora = DateTime.UtcNow;
        if (item is null)
            disc.Conteudos.Add(new ConteudoProgressoDoc { ConteudoId = conteudoId, Concluido = true, DataConclusao = agora });
        else
        {
            item.Concluido = true;
            item.DataConclusao = agora;
        }

        RecalcularPercentuais(doc);

        await _col.ReplaceOneAsync(
            x => x.Id == id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    private static void RecalcularPercentuais(AlunoCursoProgressoDoc doc)
    {
        foreach (var d in doc.Disciplinas)
        {
            var total = d.Conteudos.Count;
            var ok = d.Conteudos.Count(c => c.Concluido);
            d.Percentual = total == 0 ? 100m : Math.Round(100m * ok / total, 2);
        }
    }

    private static string BuildId(int estudanteId, int cursoAcademicoId) => $"{estudanteId}:{cursoAcademicoId}";

    private static AlunoCursoProgressoDto Map(AlunoCursoProgressoDoc doc)
    {
        return new AlunoCursoProgressoDto
        {
            AlunoId = doc.AlunoId,
            CursoId = doc.CursoId,
            Disciplinas = doc.Disciplinas.Select(d => new DisciplinaProgressoDto
            {
                DisciplinaId = d.DisciplinaId,
                Percentual = d.Percentual,
                Conteudos = d.Conteudos.Select(c => new ConteudoProgressoDto
                {
                    ConteudoId = c.ConteudoId,
                    Concluido = c.Concluido,
                    DataConclusao = c.DataConclusao
                }).ToList()
            }).ToList()
        };
    }

    private static AlunoCursoProgressoDoc Map(AlunoCursoProgressoDto dto)
    {
        return new AlunoCursoProgressoDoc
        {
            Id = BuildId(dto.AlunoId, dto.CursoId),
            AlunoId = dto.AlunoId,
            CursoId = dto.CursoId,
            Disciplinas = dto.Disciplinas.Select(d => new DisciplinaProgressoDoc
            {
                DisciplinaId = d.DisciplinaId,
                Percentual = d.Percentual,
                Conteudos = d.Conteudos.Select(c => new ConteudoProgressoDoc
                {
                    ConteudoId = c.ConteudoId,
                    Concluido = c.Concluido,
                    DataConclusao = c.DataConclusao
                }).ToList()
            }).ToList()
        };
    }

    private sealed class AlunoCursoProgressoDoc
    {
        public string Id { get; set; } = string.Empty;
        public int AlunoId { get; set; }
        public int CursoId { get; set; }
        public List<DisciplinaProgressoDoc> Disciplinas { get; set; } = new();
    }

    private sealed class DisciplinaProgressoDoc
    {
        public int DisciplinaId { get; set; }
        public decimal Percentual { get; set; }
        public List<ConteudoProgressoDoc> Conteudos { get; set; } = new();
    }

    private sealed class ConteudoProgressoDoc
    {
        public int ConteudoId { get; set; }
        public bool Concluido { get; set; }
        public DateTime? DataConclusao { get; set; }
    }
}
