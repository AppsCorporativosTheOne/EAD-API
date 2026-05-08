using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class ConteudoRepository : IConteudoRepository
{
    private readonly AcademicMySqlDbContext _db;

    public ConteudoRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public Task AdicionarAsync(Conteudo conteudo, CancellationToken cancellationToken = default)
    {
        _db.ConteudosEad.Add(conteudo);
        return Task.CompletedTask;
    }

    public async Task<Conteudo?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.ConteudosEad.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Conteudo>> ListarPorDisciplinaEadIdAsync(int disciplinaEadId, CancellationToken cancellationToken = default)
    {
        return await _db.ConteudosEad.AsNoTracking()
            .Where(x => x.DisciplinaEadId == disciplinaEadId)
            .OrderBy(x => x.Ordem)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Conteudo>> ListarPorCursoEadIdAsync(int cursoEadId, CancellationToken cancellationToken = default)
    {
        return await _db.ConteudosEad.AsNoTracking()
            .Where(c => _db.DisciplinasEad.Any(d => d.Id == c.DisciplinaEadId && d.CursoEadId == cursoEadId))
            .OrderBy(c => c.DisciplinaEadId)
            .ThenBy(c => c.Ordem)
            .ToListAsync(cancellationToken);
    }
}
