using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface IDependenciaRepository
{
    Task AdicionarAsync(Dependencia dependencia, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dependencia>> ListarPorCursoEadAsync(int cursoEadId, CancellationToken cancellationToken = default);
}
