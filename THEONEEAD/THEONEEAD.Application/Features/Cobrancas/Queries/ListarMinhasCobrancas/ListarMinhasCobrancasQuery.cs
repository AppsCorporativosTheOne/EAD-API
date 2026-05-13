using System.Linq;
using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cobrancas.Dtos;

namespace THEONEEAD.Application.Features.Cobrancas.Queries.ListarMinhasCobrancas;

public sealed record ListarMinhasCobrancasQuery : IRequest<IReadOnlyList<CobrancaParcelaDto>>;

public sealed class ListarMinhasCobrancasQueryHandler : IRequestHandler<ListarMinhasCobrancasQuery, IReadOnlyList<CobrancaParcelaDto>>
{
    private readonly ICurrentUserService _user;
    private readonly ICobrancaRepository _cobranca;
    private readonly ICobrancaCalendarioSincronizador _sync;

    public ListarMinhasCobrancasQueryHandler(
        ICurrentUserService user,
        ICobrancaRepository cobranca,
        ICobrancaCalendarioSincronizador sync)
    {
        _user = user;
        _cobranca = cobranca;
        _sync = sync;
    }

    public async Task<IReadOnlyList<CobrancaParcelaDto>> Handle(ListarMinhasCobrancasQuery request, CancellationToken cancellationToken)
    {
        var eid = _user.EstudanteId;
        if (!eid.HasValue || eid.Value <= 0)
            return Array.Empty<CobrancaParcelaDto>();

        var list = await _cobranca.ListarParcelasAsync(eid, null, cancellationToken);
        await _sync.SincronizarParcelasAsync(list.Select(x => x.Id), cancellationToken);
        return await _cobranca.ListarParcelasAsync(eid, null, cancellationToken);
    }
}
