namespace THEONEEAD.Application.Auth;

public interface IEmailCodigoConfirmacao
{
    Task EnviarCodigoConfirmacaoAsync(string emailDestinatario, string assunto, CancellationToken cancellationToken = default);
}
