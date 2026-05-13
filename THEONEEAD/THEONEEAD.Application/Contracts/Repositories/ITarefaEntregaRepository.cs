namespace THEONEEAD.Application.Contracts.Repositories;

public interface ITarefaEntregaRepository
{
    Task RegistrarEntregaAsync(TarefaEntregaDto entrega, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TarefaEntregaDto>> ListarPendentesAvaliacaoAsync(int estudanteId, CancellationToken cancellationToken = default);

    /// <summary>
    /// <paramref name="apenasPendentes"/>: <see langword="null"/> = todas; <see langword="true"/> = pendentes de correção;
    /// <see langword="false"/> = já avaliadas.
    /// </summary>
    Task<IReadOnlyList<TarefaEntregaDto>> ListarEntregasParaCorrecaoAsync(
        bool? apenasPendentes,
        int? cursoAcademicoId,
        int? conteudoId,
        int? estudanteId,
        int limite,
        CancellationToken cancellationToken = default);

    Task<TarefaEntregaDto?> ObterEntregaPorIdAsync(string id, CancellationToken cancellationToken = default);

    Task<bool> AvaliarEntregaAsync(string id, decimal nota, string? comentarioCorrecao, string avaliadorLogin, CancellationToken cancellationToken = default);
}

public sealed class TarefaEntregaDto
{
    public string? Id { get; set; }

    public int EstudanteId { get; set; }
    public int ConteudoId { get; set; }
    public int CursoAcademicoId { get; set; }
    public string? Observacao { get; set; }
    public string? UrlArquivo { get; set; }
    public DateTime EntregueEm { get; set; }

    /// <summary><see langword="null"/> ou <see langword="true"/> = aguardando correção (documentos antigos sem campo).</summary>
    public bool? PendenteCorrecao { get; set; }

    public decimal? Nota { get; set; }
    public string? ComentarioCorrecao { get; set; }
    public DateTime? AvaliadoEm { get; set; }
    public string? AvaliadoPor { get; set; }
}
