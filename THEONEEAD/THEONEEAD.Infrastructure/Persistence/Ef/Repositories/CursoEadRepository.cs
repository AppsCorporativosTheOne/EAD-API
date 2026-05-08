using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class CursoEadRepository : ICursoEadRepository
{
    private readonly AcademicMySqlDbContext _db;

    public CursoEadRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public Task AdicionarAsync(CursoEad curso, CancellationToken cancellationToken = default)
    {
        _db.CursoEad.Add(curso);
        return Task.CompletedTask;
    }

    public async Task<CursoEad?> ObterPorCursoAcademicoIdAsync(int cursoAcademicoId, CancellationToken cancellationToken = default)
    {
        return await _db.CursoEad.AsNoTracking().FirstOrDefaultAsync(x => x.CursoId == cursoAcademicoId, cancellationToken);
    }

    public async Task<CursoEad?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.CursoEad.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<CursoEad>> ListarTodosAsync(CancellationToken cancellationToken = default)
    {
        return await _db.CursoEad.AsNoTracking().OrderBy(x => x.Nome).ToListAsync(cancellationToken);
    }
}
