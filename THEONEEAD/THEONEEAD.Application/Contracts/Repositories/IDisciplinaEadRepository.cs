using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface IDisciplinaEadRepository
{
    Task<DisciplinaEad?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DisciplinaEad>> ListarPorCursoEadIdAsync(int cursoEadId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(DisciplinaEad disciplina, CancellationToken cancellationToken = default);
}
