namespace THEONEEAD.Application.Contracts.Repositories;

public interface IAcademicReadRepository
{
    /// <summary>Cursos EAD (tipo_curso = 2) em que o estudante está matriculado.</summary>
    Task<IReadOnlyList<MatriculaCursoAcademicoDto>> ListarMatriculasEadDoEstudanteAsync(int estudanteId, CancellationToken cancellationToken = default);

    Task<bool> CursoAcademicoEhEadAsync(int cursoAcademicoId, CancellationToken cancellationToken = default);

    Task<string?> ObterNomeCursoAcademicoAsync(int cursoAcademicoId, CancellationToken cancellationToken = default);
}

public sealed record MatriculaCursoAcademicoDto(int CursoAcademicoId, string NomeCurso);
