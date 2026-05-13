namespace THEONEEAD.Application.Features.Cobrancas;

public static class CobrancaRecorrenciaDatas
{
    /// <summary>Gera vencimentos mensais: primeiro = início do período + 10 dias; depois +1 mês até o fim (inclusivo).</summary>
    public static IReadOnlyList<DateTime> CalcularVencimentosMensais(DateTime inicioPeriodoUtcDate, DateTime? dataFimRecorrenciaOpcional, DateTime relogioUtc)
    {
        _ = relogioUtc;
        var inicio = inicioPeriodoUtcDate.Date;
        var fim = (dataFimRecorrenciaOpcional?.Date) ?? inicio.AddMonths(24);
        var primeiro = inicio.AddDays(10);
        var lista = new List<DateTime>();
        var d = primeiro;
        while (d <= fim)
        {
            lista.Add(d);
            d = d.AddMonths(1);
        }

        return lista;
    }
}
