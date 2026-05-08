namespace THEONEEAD.Application.Auth;

/// <summary>Geração e validação do código numérico enviado por e-mail.</summary>
public interface ICodigoNumericoAcesso
{
    string GerarCodigo();
    bool CodigoValido(string code, TimeSpan expiracao, out DateTime generatedTimeUtc);
}
