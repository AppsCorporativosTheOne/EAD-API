using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using THEONEEAD.Application.Auth;

namespace THEONEEAD.Infrastructure.Auth;

public sealed class JwtIssuer : IJwtIssuer
{
    private readonly JwtSettings _settings;

    public JwtIssuer(JwtSettings settings)
    {
        _settings = settings;
    }

    public string GerarTokenLogin(string loginEmail, byte perfil, int? estudanteIdAcademico)
    {
        var roleName = EadAuthRoles.ParaNomeRole(perfil);
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, loginEmail),
            new Claim(JwtRegisteredClaimNames.Email, loginEmail),
            new Claim("perfil", perfil.ToString()),
            new Claim("ead_role", roleName),
            new Claim(ClaimTypes.Role, roleName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (estudanteIdAcademico is > 0)
            claims.Add(new Claim("estudante_id", estudanteIdAcademico.Value.ToString()));

        return EmitirJwt(claims, TimeSpan.FromMinutes(_settings.AccessTokenExpiration));
    }

    public string GerarTokenRecuperacaoSenha(string loginEmail)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, loginEmail),
            new Claim(JwtRegisteredClaimNames.Email, loginEmail),
            new Claim("tipo", "recuperar_senha"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        return EmitirJwt(claims, TimeSpan.FromMinutes(_settings.Token30MinExpiration));
    }

    public string GerarTokenValidacaoPrimeiroAcesso(string loginEmail)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, loginEmail),
            new Claim(JwtRegisteredClaimNames.Email, loginEmail),
            new Claim("tipo", "validar_email"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        return EmitirJwt(claims, TimeSpan.FromMinutes(_settings.Token30MinExpiration));
    }

    private string EmitirJwt(IEnumerable<Claim> claims, TimeSpan expiracao)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.Add(expiracao),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
