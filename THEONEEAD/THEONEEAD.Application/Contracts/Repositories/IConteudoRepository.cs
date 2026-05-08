using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface IConteudoRepository
{
    Task<Conteudo?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Conteudo>> ListarPorDisciplinaEadIdAsync(int disciplinaEadId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Conteudo>> ListarPorCursoEadIdAsync(int cursoEadId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Conteudo conteudo, CancellationToken cancellationToken = default);
}
