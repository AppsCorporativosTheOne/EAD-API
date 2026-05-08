namespace THEONEEAD.Infrastructure.Auth;

public sealed class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    /// <summary>Minutos de validade do JWT de sessão (<c>JwtSettings:AccessTokenExpiration</c>).</summary>
    public int AccessTokenExpiration { get; set; }

    /// <summary>Minutos de validade do JWT auxiliar (recuperação de senha e validação de e-mail).</summary>
    public int Token30MinExpiration { get; set; }
}
