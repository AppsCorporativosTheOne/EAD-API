using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface ICursoEadRepository
{
    Task<CursoEad?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CursoEad?> ObterPorCursoAcademicoIdAsync(int cursoAcademicoId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(CursoEad curso, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CursoEad>> ListarTodosAsync(CancellationToken cancellationToken = default);
}
