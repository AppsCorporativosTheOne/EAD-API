using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Cobrancas.Commands.MarcarCobrancaPaga;

public sealed record MarcarCobrancaPagaCommand(long ParcelaId) : IRequest;

public sealed class MarcarCobrancaPagaCommandHandler : IRequestHandler<MarcarCobrancaPagaCommand>
{
    private readonly ICobrancaRepository _cobranca;
    private readonly ICobrancaCalendarioSincronizador _sync;

    public MarcarCobrancaPagaCommandHandler(ICobrancaRepository cobranca, ICobrancaCalendarioSincronizador sync)
    {
        _cobranca = cobranca;
        _sync = sync;
    }

    public async Task Handle(MarcarCobrancaPagaCommand request, CancellationToken cancellationToken)
    {
        var p = await _cobranca.ObterParcelaPorIdAsync(request.ParcelaId, cancellationToken);
        if (p is null)
            throw new InvalidOperationException("Cobrança não encontrada.");

        await _cobranca.MarcarAdministradorPagoAsync(request.ParcelaId, cancellationToken);
        await _sync.SincronizarParcelaAsync(request.ParcelaId, cancellationToken);
    }
}
