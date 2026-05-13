using System.Linq;
using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cobrancas.Dtos;

namespace THEONEEAD.Application.Features.Cobrancas.Queries.ListarCobrancasAdmin;

public sealed record ListarCobrancasAdminQuery(int? EstudanteId, int? CursoAcademicoId) : IRequest<IReadOnlyList<CobrancaParcelaDto>>;

public sealed class ListarCobrancasAdminQueryHandler : IRequestHandler<ListarCobrancasAdminQuery, IReadOnlyList<CobrancaParcelaDto>>
{
    private readonly ICobrancaRepository _cobranca;
    private readonly ICobrancaCalendarioSincronizador _sync;

    public ListarCobrancasAdminQueryHandler(ICobrancaRepository cobranca, ICobrancaCalendarioSincronizador sync)
    {
        _cobranca = cobranca;
        _sync = sync;
    }

    public async Task<IReadOnlyList<CobrancaParcelaDto>> Handle(ListarCobrancasAdminQuery request, CancellationToken cancellationToken)
    {
        var list = await _cobranca.ListarParcelasAsync(request.EstudanteId, request.CursoAcademicoId, cancellationToken);
        await _sync.SincronizarParcelasAsync(list.Select(x => x.Id), cancellationToken);
        return await _cobranca.ListarParcelasAsync(request.EstudanteId, request.CursoAcademicoId, cancellationToken);
    }
}
