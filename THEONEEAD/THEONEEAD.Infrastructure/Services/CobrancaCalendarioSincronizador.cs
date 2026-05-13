using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Calendario.Dtos;
using THEONEEAD.Application.Features.Cobrancas;

namespace THEONEEAD.Infrastructure.Services;

public sealed class CobrancaCalendarioSincronizador : ICobrancaCalendarioSincronizador
{
    private readonly ICobrancaRepository _cobranca;
    private readonly ICalendarioEventosRepository _calendario;

    public CobrancaCalendarioSincronizador(ICobrancaRepository cobranca, ICalendarioEventosRepository calendario)
    {
        _cobranca = cobranca;
        _calendario = calendario;
    }

    public async Task SincronizarParcelaAsync(long parcelaId, CancellationToken cancellationToken = default)
    {
        var parcela = await _cobranca.ObterParcelaPorIdAsync(parcelaId, cancellationToken);
        if (parcela is null)
            return;

        var agora = DateTime.UtcNow;
        var situacao = CobrancaSituacao.Resolver(parcela.DataVencimentoUtc, parcela.AdministradorMarcouPago, agora);
        var deveEvento = CobrancaSituacao.DeveTerEventoNoCalendario(situacao);

        if (deveEvento && string.IsNullOrWhiteSpace(parcela.CalendarioEventoId))
        {
            var start = DateTime.SpecifyKind(parcela.DataVencimentoUtc.Date, DateTimeKind.Utc);
            var titulo = $"Vencimento · {parcela.Titulo} ({parcela.NomeCurso})";
            var id = await _calendario.CriarAsync(
                new FullCalendarEventoPersistencia
                {
                    Title = titulo,
                    StartUtc = start,
                    EndUtc = null,
                    AllDay = true,
                    BackgroundColor = "#78350f",
                    BorderColor = "#fbbf24",
                    TextColor = "#fffbeb",
                    EstudanteIdDestino = parcela.EstudanteId,
                },
                cancellationToken);

            await _cobranca.AtualizarCalendarioEventoIdAsync(parcelaId, id, cancellationToken);
        }
        else if (!deveEvento && !string.IsNullOrWhiteSpace(parcela.CalendarioEventoId))
        {
            await _calendario.ExcluirAsync(parcela.CalendarioEventoId, cancellationToken);
            await _cobranca.AtualizarCalendarioEventoIdAsync(parcelaId, null, cancellationToken);
        }
    }

    public async Task SincronizarParcelasAsync(IEnumerable<long> parcelaIds, CancellationToken cancellationToken = default)
    {
        foreach (var id in parcelaIds.Distinct())
            await SincronizarParcelaAsync(id, cancellationToken);
    }
}
