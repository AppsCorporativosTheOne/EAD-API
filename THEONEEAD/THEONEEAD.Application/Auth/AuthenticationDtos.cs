namespace THEONEEAD.Application.Auth;

public sealed record AutenticacaoRequestDto(string? Login, string? Senha);

public sealed record AutenticacaoResponseDto(
    string AccessToken,
    DateTime DataAcesso,
    string? Login,
    string EadRole,
    byte Perfil);

public sealed record EsqueciSenhaRequest(string? Login, string? Cpf);

public sealed record PrimeiroAcessoRequest(string? Email, string? Senha, string? SenhaConfirmacao, string? Cpf);

public sealed record ValidarCodigoRequest(string? CodigoAcesso, string? TokenAcesso);

public sealed record TrocarSenhaRequest(string? RecuperaSenhaToken, string? Code, string? NovaSenha);

/// <summary>Resposta com status, mensagem e token opcional (recuperação / primeiro acesso).</summary>
public sealed class AuthOperacaoOkResponse
{
    public int StatusCodeResponse { get; init; } = 201;
    public string Message { get; init; } = string.Empty;
    public string? Token { get; init; }
}
