using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cobrancas;
using THEONEEAD.Application.Features.Cobrancas.Dtos;
using THEONEEAD.Infrastructure.Persistence.Ef.Entities;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class CobrancaRepository : ICobrancaRepository
{
    private const int TipoCursoEad = 2;
    private const byte CobrancaTipoUnica = 0;
    private const byte CobrancaTipoRecorrente = 1;

    private readonly AcademicMySqlDbContext _db;

    public CobrancaRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public async Task<bool> ExisteMatriculaCursoEadAsync(int estudanteId, int cursoAcademicoId, CancellationToken cancellationToken = default)
    {
        return await (
            from ec in _db.EstudantesCursos.AsNoTracking()
            join c in _db.CursosAcademicos.AsNoTracking() on ec.CursoId equals c.Id
            where ec.EstudanteId == estudanteId
                  && ec.CursoId == cursoAcademicoId
                  && c.TipoCurso == TipoCursoEad
            select ec.Id).AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CobrancaParcelaDto>> ListarParcelasAsync(
        int? estudanteIdFiltro,
        int? cursoAcademicoIdFiltro,
        CancellationToken cancellationToken = default)
    {
        var q = _db.EadCobrancaParcelas.AsNoTracking().AsQueryable();
        if (estudanteIdFiltro is { } eid)
            q = q.Where(x => x.EstudanteId == eid);
        if (cursoAcademicoIdFiltro is { } cid)
            q = q.Where(x => x.CursoAcademicoId == cid);

        var rows = await (
            from p in q
            join c in _db.CursosAcademicos.AsNoTracking() on p.CursoAcademicoId equals c.Id
            orderby p.DataVencimentoUtc, p.IndiceParcela
            select new { Parcela = p, c.Curso }).ToListAsync(cancellationToken);

        var agora = DateTime.UtcNow;
        return rows.Select(x => Map(x.Parcela, x.Curso, agora)).ToList();
    }

    public async Task<CobrancaParcelaDto?> ObterParcelaPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var row = await (
            from p in _db.EadCobrancaParcelas.AsNoTracking()
            join c in _db.CursosAcademicos.AsNoTracking() on p.CursoAcademicoId equals c.Id
            where p.Id == id
            select new { Parcela = p, c.Curso }).FirstOrDefaultAsync(cancellationToken);

        if (row is null)
            return null;

        return Map(row.Parcela, row.Curso, DateTime.UtcNow);
    }

    public async Task<IReadOnlyList<long>> InserirParcelasAsync(
        IReadOnlyList<CobrancaParcelaInsercao> parcelas,
        CancellationToken cancellationToken = default)
    {
        if (parcelas.Count == 0)
            return Array.Empty<long>();

        var agora = DateTime.UtcNow;
        var entidades = new List<EadCobrancaParcelaEntity>();
        foreach (var src in parcelas)
        {
            entidades.Add(new EadCobrancaParcelaEntity
            {
                EstudanteId = src.EstudanteId,
                CursoAcademicoId = src.CursoAcademicoId,
                GrupoId = src.GrupoId,
                TipoCobranca = src.TipoCobranca,
                IndiceParcela = src.IndiceParcela,
                Titulo = src.Titulo.Trim(),
                ValorCentavos = src.ValorCentavos,
                DataVencimentoUtc = DateTime.SpecifyKind(src.DataVencimentoUtc.Date, DateTimeKind.Utc),
                AdministradorMarcouPago = false,
                CriadoEmUtc = agora,
            });
        }

        _db.EadCobrancaParcelas.AddRange(entidades);
        await _db.SaveChangesAsync(cancellationToken);
        return entidades.Select(x => x.Id).ToList();
    }

    public async Task AtualizarCalendarioEventoIdAsync(long parcelaId, string? eventoId, CancellationToken cancellationToken = default)
    {
        await _db.EadCobrancaParcelas
            .Where(x => x.Id == parcelaId)
            .ExecuteUpdateAsync(
                s => s
                    .SetProperty(x => x.CalendarioEventoId, eventoId)
                    .SetProperty(x => x.AtualizadoEmUtc, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task MarcarAdministradorPagoAsync(long parcelaId, CancellationToken cancellationToken = default)
    {
        var agora = DateTime.UtcNow;
        await _db.EadCobrancaParcelas
            .Where(x => x.Id == parcelaId)
            .ExecuteUpdateAsync(
                s => s
                    .SetProperty(x => x.AdministradorMarcouPago, true)
                    .SetProperty(x => x.DataPagoUtc, agora)
                    .SetProperty(x => x.AtualizadoEmUtc, agora),
                cancellationToken);
    }

    private static CobrancaParcelaDto Map(EadCobrancaParcelaEntity p, string nomeCurso, DateTime agoraUtc)
    {
        var status = CobrancaSituacao.Resolver(p.DataVencimentoUtc, p.AdministradorMarcouPago, agoraUtc);
        var tipo = p.TipoCobranca == CobrancaTipoRecorrente ? "recorrente" : "unica";
        return new CobrancaParcelaDto
        {
            Id = p.Id,
            EstudanteId = p.EstudanteId,
            CursoAcademicoId = p.CursoAcademicoId,
            NomeCurso = nomeCurso,
            GrupoId = p.GrupoId,
            TipoCobranca = tipo,
            IndiceParcela = p.IndiceParcela,
            Titulo = p.Titulo,
            ValorCentavos = p.ValorCentavos,
            DataVencimentoUtc = p.DataVencimentoUtc,
            Status = status,
            AdministradorMarcouPago = p.AdministradorMarcouPago,
            DataPagoUtc = p.DataPagoUtc,
            CalendarioEventoId = p.CalendarioEventoId,
        };
    }
}
