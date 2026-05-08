namespace THEONEEAD.Application.Auth;

/// <summary>Fluxos JWT, primeiro acesso, validação por código e recuperação de senha do EAD.</summary>
public interface IAuthenticationService
{
    Task<AutenticacaoResponseDto> LoginAsync(AutenticacaoRequestDto dto, CancellationToken cancellationToken = default);

    Task<string> EsqueciSenhaAsync(EsqueciSenhaRequest dto, CancellationToken cancellationToken = default);

    Task<string> PrimeiroAcessoAsync(PrimeiroAcessoRequest dto, CancellationToken cancellationToken = default);

    Task ValidarCodigoPrimeiroAcessoAsync(ValidarCodigoRequest dto, CancellationToken cancellationToken = default);

    Task TrocarSenhaAsync(TrocarSenhaRequest dto, CancellationToken cancellationToken = default);
}
