namespace THEONEEAD.Application.Common.Interfaces;

public interface ICobrancaCalendarioSincronizador
{
    Task SincronizarParcelaAsync(long parcelaId, CancellationToken cancellationToken = default);

    Task SincronizarParcelasAsync(IEnumerable<long> parcelaIds, CancellationToken cancellationToken = default);
}
