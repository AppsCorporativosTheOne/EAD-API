using THEONEEAD.Application.Features.Cobrancas.Dtos;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface ICobrancaRepository
{
    Task<bool> ExisteMatriculaCursoEadAsync(int estudanteId, int cursoAcademicoId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CobrancaParcelaDto>> ListarParcelasAsync(
        int? estudanteIdFiltro,
        int? cursoAcademicoIdFiltro,
        CancellationToken cancellationToken = default);

    Task<CobrancaParcelaDto?> ObterParcelaPorIdAsync(long id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<long>> InserirParcelasAsync(IReadOnlyList<CobrancaParcelaInsercao> parcelas, CancellationToken cancellationToken = default);

    Task AtualizarCalendarioEventoIdAsync(long parcelaId, string? eventoId, CancellationToken cancellationToken = default);

    Task MarcarAdministradorPagoAsync(long parcelaId, CancellationToken cancellationToken = default);
}
