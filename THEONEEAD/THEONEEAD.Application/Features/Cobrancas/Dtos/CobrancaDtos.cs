namespace THEONEEAD.Application.Features.Cobrancas.Dtos;

public sealed class CobrancaParcelaDto
{
    public long Id { get; init; }
    public int EstudanteId { get; init; }
    public int CursoAcademicoId { get; init; }
    public string NomeCurso { get; init; } = string.Empty;
    public Guid GrupoId { get; init; }
    public string TipoCobranca { get; init; } = string.Empty;
    public int IndiceParcela { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public long? ValorCentavos { get; init; }
    public DateTime DataVencimentoUtc { get; init; }
    public string Status { get; init; } = string.Empty;
    public bool AdministradorMarcouPago { get; init; }
    public DateTime? DataPagoUtc { get; init; }
    public string? CalendarioEventoId { get; init; }
}

public sealed class CobrancaParcelaInsercao
{
    public int EstudanteId { get; init; }
    public int CursoAcademicoId { get; init; }
    public Guid GrupoId { get; init; }
    public byte TipoCobranca { get; init; }
    public int IndiceParcela { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public long? ValorCentavos { get; init; }
    public DateTime DataVencimentoUtc { get; init; }
}
