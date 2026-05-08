namespace THEONEEAD.Application.Contracts.Repositories;

public interface ITarefaEntregaRepository
{
    Task RegistrarEntregaAsync(TarefaEntregaDto entrega, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TarefaEntregaDto>> ListarPendentesAvaliacaoAsync(int estudanteId, CancellationToken cancellationToken = default);
}

public sealed class TarefaEntregaDto
{
    public int EstudanteId { get; set; }
    public int ConteudoId { get; set; }
    public int CursoAcademicoId { get; set; }
    public string? Observacao { get; set; }
    public string? UrlArquivo { get; set; }
    public DateTime EntregueEm { get; set; }
}
