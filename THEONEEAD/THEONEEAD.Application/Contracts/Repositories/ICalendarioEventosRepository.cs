using THEONEEAD.Application.Features.Calendario.Dtos;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface ICalendarioEventosRepository
{
    /// <param name="somenteInstitucional">Administrador: apenas eventos sem estudante (não vê cobranças de alunos).</param>
    /// <param name="estudanteId">Aluno/professor: eventos institucionais + eventos pessoais deste estudante.</param>
    Task<IReadOnlyList<FullCalendarEventDto>> ListarNoIntervaloAsync(
        DateTime inicioUtc,
        DateTime fimUtc,
        bool somenteInstitucional,
        int? estudanteId,
        CancellationToken cancellationToken = default);

    Task<string> CriarAsync(FullCalendarEventoPersistencia dto, CancellationToken cancellationToken = default);

    Task<bool> AtualizarAsync(string id, FullCalendarEventoAtualizacao dto, CancellationToken cancellationToken = default);

    Task<bool> ExcluirAsync(string id, CancellationToken cancellationToken = default);
}
