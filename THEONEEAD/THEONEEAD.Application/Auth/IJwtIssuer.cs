namespace THEONEEAD.Application.Auth;

/// <summary>Emissão de JWT (implementação na Infrastructure).</summary>
public interface IJwtIssuer
{
    string GerarTokenLogin(string loginEmail, byte perfil, int? estudanteIdAcademico);
    string GerarTokenRecuperacaoSenha(string loginEmail);
    string GerarTokenValidacaoPrimeiroAcesso(string loginEmail);
}
