namespace THEONEEAD.Application.Features.Tarefas.Correcao.Dtos;

/// <summary>Item de lista para professor/administrador — entrega + contexto acadêmico EAD.</summary>
public sealed record TarefaEntregaCorrecaoItemDto(
    string Id,
    int EstudanteId,
    int ConteudoId,
    int CursoAcademicoId,
    int? CursoEadId,
    string? NomeCurso,
    int? DisciplinaEadId,
    string? NomeDisciplina,
    string? TituloConteudo,
    string? Observacao,
    string? UrlArquivo,
    DateTime EntregueEm,
    bool PendenteCorrecao,
    decimal? Nota,
    string? ComentarioCorrecao,
    DateTime? AvaliadoEm,
    string? AvaliadoPor);
