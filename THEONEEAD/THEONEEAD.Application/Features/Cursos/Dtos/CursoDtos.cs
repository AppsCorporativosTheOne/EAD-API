namespace THEONEEAD.Application.Features.Cursos.Dtos;

public sealed record CursoListagemDto(
    int CursoEadId,
    int CursoAcademicoId,
    string Nome,
    decimal Percentual);

public sealed class CursoDetalheDto
{
    public int CursoEadId { get; init; }
    public int CursoAcademicoId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public bool Sequencial { get; init; }
    public decimal Percentual { get; init; }
    public IReadOnlyList<DisciplinaDetalheDto> Disciplinas { get; init; } = Array.Empty<DisciplinaDetalheDto>();
    public ProgressoAlunoDetalheDto? Progresso { get; init; }
}

public sealed class DisciplinaDetalheDto
{
    public int Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public int Ordem { get; init; }
    public decimal Percentual { get; init; }
    public bool Bloqueada { get; init; }
    public IReadOnlyList<ConteudoDetalheDto> Conteudos { get; init; } = Array.Empty<ConteudoDetalheDto>();
}

public sealed class ConteudoDetalheDto
{
    public int Id { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public string? UrlVideo { get; init; }
    public string? UrlSlides { get; init; }
    public string? ConteudoTexto { get; init; }
    public int Ordem { get; init; }
    public int? DuracaoSegundos { get; init; }
    public bool Bloqueado { get; init; }
    public bool Concluido { get; init; }
    public DateTime? DataConclusao { get; init; }
}

public sealed class ProgressoAlunoDetalheDto
{
    public int AlunoId { get; init; }
    public int CursoAcademicoId { get; init; }
    public IReadOnlyList<DisciplinaProgressoDetalheDto> Disciplinas { get; init; } = Array.Empty<DisciplinaProgressoDetalheDto>();
}

public sealed class DisciplinaProgressoDetalheDto
{
    public int DisciplinaId { get; init; }
    public decimal Percentual { get; init; }
    public IReadOnlyList<ConteudoProgressoDetalheDto> Conteudos { get; init; } = Array.Empty<ConteudoProgressoDetalheDto>();
}

public sealed class ConteudoProgressoDetalheDto
{
    public int ConteudoId { get; init; }
    public bool Concluido { get; init; }
    public DateTime? DataConclusao { get; init; }
}
