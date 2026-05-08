using System.Net;
using System.Net.Mail;
using THEONEEAD.Application.Auth;

namespace THEONEEAD.Infrastructure.Auth;

/// <summary>Envia e-mail HTML com código numérico (sem dependência de arquivos de logo locais).</summary>
public sealed class EmailCodigoConfirmacaoService : IEmailCodigoConfirmacao
{
    private readonly EmailSettings _email;
    private readonly ICodigoNumericoAcesso _codigo;

    public EmailCodigoConfirmacaoService(EmailSettings email, ICodigoNumericoAcesso codigo)
    {
        _email = email;
        _codigo = codigo;
    }

    public async Task EnviarCodigoConfirmacaoAsync(string emailDestinatario, string assunto, CancellationToken cancellationToken = default)
    {
        var code = _codigo.GerarCodigo();
        var html = HtmlCorpo(code);
        using var mensagem = new MailMessage(new MailAddress(_email.From, "THEONEEAD"), new MailAddress(emailDestinatario))
        {
            Subject = assunto,
            IsBodyHtml = true,
            Body = html
        };

        using var smtp = new SmtpClient(_email.Smtp, _email.Port)
        {
            Credentials = new NetworkCredential(_email.From, _email.Password),
            EnableSsl = true
        };

        await smtp.SendMailAsync(mensagem, cancellationToken);
    }

    private static string HtmlCorpo(string code)
    {
        var expira = DateTime.UtcNow.AddMinutes(30).ToString("dd/MM/yyyy HH:mm:ss");
        return $"""
                <!DOCTYPE html>
                <html lang="pt-br">
                <head><meta charset="UTF-8"></head>
                <body style="font-family:Arial,sans-serif;background:#f8f9fa;padding:20px;">
                  <div style="max-width:600px;margin:auto;background:#fff;border-radius:10px;padding:30px;">
                    <h1 style="font-size:24px;color:#111;">Código de confirmação</h1>
                    <p>Copie e cole este código temporário:</p>
                    <div style="font-size:32px;font-weight:bold;background:#f2f2f2;padding:20px;text-align:center;letter-spacing:5px;border-left:6px solid #8f5cc9;">{code}</div>
                    <ul style="color:#555;">
                      <li><strong>Não compartilhe</strong> este código.</li>
                      <li>Use o código dentro da validade configurada pela API (referência UTC {expira}).</li>
                    </ul>
                  </div>
                </body>
                </html>
                """;
    }
}
