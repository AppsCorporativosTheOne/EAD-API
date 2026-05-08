using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class AcademicReadRepository : IAcademicReadRepository
{
    private const int TipoCursoEad = 2;

    private readonly AcademicMySqlDbContext _db;

    public AcademicReadRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<MatriculaCursoAcademicoDto>> ListarMatriculasEadDoEstudanteAsync(int estudanteId, CancellationToken cancellationToken = default)
    {
        var query =
            from ec in _db.EstudantesCursos.AsNoTracking()
            join c in _db.CursosAcademicos.AsNoTracking() on ec.CursoId equals c.Id
            where ec.EstudanteId == estudanteId
                  && ec.CursoId != null
                  && c.TipoCurso == TipoCursoEad
            select new MatriculaCursoAcademicoDto(ec.CursoId!.Value, c.Curso);

        return await query.Distinct().ToListAsync(cancellationToken);
    }

    public async Task<bool> CursoAcademicoEhEadAsync(int cursoAcademicoId, CancellationToken cancellationToken = default)
    {
        return await _db.CursosAcademicos.AsNoTracking()
            .AnyAsync(c => c.Id == cursoAcademicoId && c.TipoCurso == TipoCursoEad, cancellationToken);
    }

    public async Task<string?> ObterNomeCursoAcademicoAsync(int cursoAcademicoId, CancellationToken cancellationToken = default)
    {
        return await _db.CursosAcademicos.AsNoTracking()
            .Where(c => c.Id == cursoAcademicoId)
            .Select(c => c.Curso)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
