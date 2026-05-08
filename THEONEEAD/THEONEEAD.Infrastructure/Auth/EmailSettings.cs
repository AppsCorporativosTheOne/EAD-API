namespace THEONEEAD.Infrastructure.Auth;

/// <summary>Configurações SMTP lidas da seção <c>Email</c> dos appsettings.</summary>
public sealed class EmailSettings
{
    public string From { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Smtp { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string? FrontURL { get; set; }
    public bool IsHtml { get; set; } = true;
}
