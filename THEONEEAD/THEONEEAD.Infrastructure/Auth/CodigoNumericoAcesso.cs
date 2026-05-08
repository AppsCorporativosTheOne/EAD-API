using THEONEEAD.Application.Auth;

namespace THEONEEAD.Infrastructure.Auth;

/// <summary>Geração determinística baseada na hora atual (UTC), usada apenas para o código exibido no e-mail.</summary>
public sealed class CodigoNumericoAcesso : ICodigoNumericoAcesso
{
    private const int SecretMultiplier = 37;
    private const int MaxCode = 999999;

    public string GerarCodigo()
    {
        var now = DateTime.UtcNow;
        var minutesSinceMidnight = (int)(now - now.Date).TotalMinutes;
        var code = minutesSinceMidnight * SecretMultiplier % MaxCode;
        return code.ToString("D6");
    }

    public bool CodigoValido(string code, TimeSpan expiration, out DateTime generatedTimeUtc)
    {
        if (!int.TryParse(code, out var codeValue))
        {
            generatedTimeUtc = DateTime.MinValue;
            return false;
        }

        var today = DateTime.UtcNow.Date;

        for (var i = 0; i <= 1440; i++)
        {
            var testCode = i * SecretMultiplier % MaxCode;
            if (testCode != codeValue) continue;

            generatedTimeUtc = today.AddMinutes(i);
            return DateTime.UtcNow <= generatedTimeUtc.Add(expiration);
        }

        generatedTimeUtc = DateTime.MinValue;
        return false;
    }
}
