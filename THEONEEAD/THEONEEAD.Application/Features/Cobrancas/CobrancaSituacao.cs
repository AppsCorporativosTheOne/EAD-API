namespace THEONEEAD.Application.Features.Cobrancas;

/// <summary>Regras de status (sem API de pagamento): indisponível até 15 dias antes do vencimento;
/// aguardando pagamento até o dia do vencimento; após vencimento sem marcar pago → em aberto.</summary>
public static class CobrancaSituacao
{
    public const string Indisponivel = "indisponivel";
    public const string AguardandoPagamento = "aguardandoPagamento";
    public const string Pago = "pago";
    public const string EmAberto = "emAberto";

    public static string Resolver(DateTime dataVencimentoUtc, bool administradorMarcouPago, DateTime agoraUtc)
    {
        if (administradorMarcouPago)
            return Pago;

        var hoje = agoraUtc.Date;
        var venc = dataVencimentoUtc.Date;
        var limiteDisponibilidade = venc.AddDays(-15);

        if (hoje < limiteDisponibilidade)
            return Indisponivel;
        if (hoje <= venc)
            return AguardandoPagamento;
        return EmAberto;
    }

    public static bool DeveTerEventoNoCalendario(string situacao) =>
        string.Equals(situacao, AguardandoPagamento, StringComparison.Ordinal);
}
