namespace THEONEEAD.Application.Contracts.Repositories;

public interface IProgressoAlunoRepository
{
    Task<AlunoCursoProgressoDto?> ObterAsync(int estudanteId, int cursoAcademicoId, CancellationToken cancellationToken = default);

    Task SalvarAsync(AlunoCursoProgressoDto progresso, CancellationToken cancellationToken = default);

    Task MarcarConteudoConcluidoAsync(int estudanteId, int cursoAcademicoId, int disciplinaEadId, int conteudoId, CancellationToken cancellationToken = default);
}

public sealed class AlunoCursoProgressoDto
{
    public int AlunoId { get; set; }
    public int CursoId { get; set; }
    public List<DisciplinaProgressoDto> Disciplinas { get; set; } = new();
}

public sealed class DisciplinaProgressoDto
{
    public int DisciplinaId { get; set; }
    public decimal Percentual { get; set; }
    public List<ConteudoProgressoDto> Conteudos { get; set; } = new();
}

public sealed class ConteudoProgressoDto
{
    public int ConteudoId { get; set; }
    public bool Concluido { get; set; }
    public DateTime? DataConclusao { get; set; }
}
