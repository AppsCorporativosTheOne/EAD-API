using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Infrastructure.Persistence.Ef;
using THEONEEAD.Infrastructure.Persistence.Ef.Entities;

namespace THEONEEAD.Infrastructure.Auth;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly AcademicMySqlDbContext _db;
    private readonly IPasswordHasherEad _passwordHasher;
    private readonly IJwtIssuer _jwt;
    private readonly ICodigoNumericoAcesso _codigoNumerico;
    private readonly IEmailCodigoConfirmacao _emailCodigo;

    public AuthenticationService(
        AcademicMySqlDbContext db,
        IPasswordHasherEad passwordHasher,
        IJwtIssuer jwt,
        ICodigoNumericoAcesso codigoNumerico,
        IEmailCodigoConfirmacao emailCodigo)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
        _codigoNumerico = codigoNumerico;
        _emailCodigo = emailCodigo;
    }

    public async Task<AutenticacaoResponseDto> LoginAsync(AutenticacaoRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Senha))
            throw new AuthenticationFailureException("Login e senha são obrigatórios.");

        var loginNorm = NormalizeEmail(dto.Login);
        var usuario = await _db.UsuariosEad.FirstOrDefaultAsync(u => u.Login == loginNorm, cancellationToken);

        if (usuario is null)
            throw new AuthenticationFailureException("Dados de acesso incorretos.");

        if (!usuario.Status)
            throw new AuthenticationFailureException("Usuário inativo; realize o primeiro acesso.");

        if (!_passwordHasher.Verify(dto.Senha, usuario.Senha))
            throw new AuthenticationFailureException("Dados de acesso incorretos.");

        var estudanteId = await ResolverEstudanteIdParaLoginAsync(usuario, loginNorm, cancellationToken);

        usuario.UltimoAcessoUtc = DateTime.UtcNow;
        if (estudanteId is > 0)
            usuario.EstudanteIdAcademico = estudanteId;
        await _db.SaveChangesAsync(cancellationToken);

        var tokenEstudante = estudanteId is > 0
            ? estudanteId
            : usuario.EstudanteIdAcademico is > 0 ? usuario.EstudanteIdAcademico : null;

        var token = _jwt.GerarTokenLogin(loginNorm, usuario.Perfil, tokenEstudante);

        var role = EadAuthRoles.ParaNomeRole(usuario.Perfil);
        return new AutenticacaoResponseDto(token, DateTime.UtcNow, loginNorm, role, usuario.Perfil);
    }

    public async Task<string> EsqueciSenhaAsync(EsqueciSenhaRequest dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Cpf))
            throw new InvalidOperationException("Login e CPF são obrigatórios.");

        var estudante = await BuscarEstudantePorCpfAsync(dto.Cpf, cancellationToken);
        if (estudante is null)
            throw new InvalidOperationException("Dados informados estão incorretos.");

        var loginNorm = NormalizeEmail(dto.Login);
        if (!EmailsIguais(estudante.Email, loginNorm))
            throw new InvalidOperationException("Dados informados estão incorretos.");

        var usuario = await _db.UsuariosEad.FirstOrDefaultAsync(u => u.Login == loginNorm, cancellationToken);
        if (usuario is null)
            throw new InvalidOperationException("Dados informados estão incorretos.");

        var token = _jwt.GerarTokenRecuperacaoSenha(loginNorm);
        usuario.RecuperaSenhaToken = token;
        await _db.SaveChangesAsync(cancellationToken);

        await _emailCodigo.EnviarCodigoConfirmacaoAsync(
            loginNorm,
            "Confirme seu email de recuperação.",
            cancellationToken);

        return token;
    }

    public async Task<string> PrimeiroAcessoAsync(PrimeiroAcessoRequest dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Cpf) ||
            string.IsNullOrWhiteSpace(dto.Senha))
            throw new InvalidOperationException("E-mail, CPF e senha são obrigatórios.");

        if (!string.Equals(dto.Senha, dto.SenhaConfirmacao, StringComparison.Ordinal))
            throw new InvalidOperationException("Senha e confirmação não conferem.");

        var emailNorm = NormalizeEmail(dto.Email);
        var estudante = await BuscarEstudantePorCpfEEmailAcademicoAsync(dto.Cpf, emailNorm, cancellationToken);

        var usuario = await _db.UsuariosEad.FirstOrDefaultAsync(u => u.Login == emailNorm, cancellationToken);
        string tokenValidacaoEmail;

        if (usuario != null)
        {
            if (usuario.Status)
                throw new AuthenticationFailureException("Primeiro acesso já cadastrado; use recuperação de senha se necessário.");

            tokenValidacaoEmail = _jwt.GerarTokenValidacaoPrimeiroAcesso(emailNorm);
            usuario.TokenPrimeiroAcessoEmail = tokenValidacaoEmail;
            usuario.EstudanteIdAcademico = estudante.Id;
        }
        else
        {
            tokenValidacaoEmail = _jwt.GerarTokenValidacaoPrimeiroAcesso(emailNorm);
            usuario = new UsuarioEadEntity
            {
                Login = emailNorm,
                Senha = _passwordHasher.Hash(dto.Senha),
                Status = false,
                Perfil = EadPerfilCodigos.Aluno,
                TokenPrimeiroAcessoEmail = tokenValidacaoEmail,
                EstudanteIdAcademico = estudante.Id
            };

            _db.UsuariosEad.Add(usuario);
        }

        await _db.SaveChangesAsync(cancellationToken);

        await _emailCodigo.EnviarCodigoConfirmacaoAsync(emailNorm, "Confirme seu acesso.", cancellationToken);

        return tokenValidacaoEmail;
    }

    public async Task ValidarCodigoPrimeiroAcessoAsync(ValidarCodigoRequest dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.CodigoAcesso) || string.IsNullOrWhiteSpace(dto.TokenAcesso))
            throw new InvalidOperationException("Código e token de acesso são obrigatórios.");

        if (!_codigoNumerico.CodigoValido(dto.CodigoAcesso, TimeSpan.FromMinutes(30), out _))
            throw new AuthenticationFailureException("O código informado é inválido ou expirou.");

        var usuario = await _db.UsuariosEad.FirstOrDefaultAsync(u => u.TokenPrimeiroAcessoEmail == dto.TokenAcesso, cancellationToken);
        if (usuario is null)
            throw new AuthenticationFailureException("Token de validação inválido.");

        var loginNorm = NormalizeEmail(usuario.Login);
        var estudante =
            usuario.EstudanteIdAcademico is { } seId && seId > 0
                ? await _db.Estudantes.FirstOrDefaultAsync(e => e.Id == seId, cancellationToken)
                : await BuscarEstudantePorEmailAsync(loginNorm, cancellationToken);

        if (estudante is null)
            throw new InvalidOperationException("Não foi possível resolver o estudante pelo login.");

        usuario.TokenPrimeiroAcessoEmail = null;
        usuario.Status = true;
        usuario.EstudanteIdAcademico = estudante.Id;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task TrocarSenhaAsync(TrocarSenhaRequest dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.RecuperaSenhaToken) ||
            string.IsNullOrWhiteSpace(dto.Code) ||
            string.IsNullOrWhiteSpace(dto.NovaSenha))
            throw new InvalidOperationException("Token, código e nova senha são obrigatórios.");

        var usuario =
            await _db.UsuariosEad.FirstOrDefaultAsync(u => u.RecuperaSenhaToken == dto.RecuperaSenhaToken, cancellationToken);

        if (usuario is null)
            throw new AuthenticationFailureException("Token de recuperação inválido.");

        if (!_codigoNumerico.CodigoValido(dto.Code, TimeSpan.FromMinutes(30), out _))
            throw new AuthenticationFailureException("O código informado é inválido ou expirou.");

        usuario.Senha = _passwordHasher.Hash(dto.NovaSenha);
        usuario.RecuperaSenhaToken = null;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<int?> ResolverEstudanteIdParaLoginAsync(UsuarioEadEntity usuario, string loginNorm, CancellationToken cancellationToken)
    {
        if (usuario.Perfil == EadPerfilCodigos.Aluno)
            return await ResolverEstudanteIdAlunoObrigatorioAsync(usuario, loginNorm, cancellationToken);

        if (usuario.EstudanteIdAcademico is { } id && id > 0)
        {
            var existe = await _db.Estudantes.AnyAsync(e => e.Id == id, cancellationToken);
            if (existe) return id;
        }

        var porEmail = await BuscarEstudantePorEmailAsync(loginNorm, cancellationToken);
        return porEmail?.Id;
    }

    private async Task<int> ResolverEstudanteIdAlunoObrigatorioAsync(UsuarioEadEntity usuario, string loginNorm, CancellationToken cancellationToken)
    {
        if (usuario.EstudanteIdAcademico is { } id && id > 0)
        {
            var existe = await _db.Estudantes.AnyAsync(e => e.Id == id, cancellationToken);
            if (existe) return id;
        }

        var porEmail = await BuscarEstudantePorEmailAsync(loginNorm, cancellationToken);
        if (porEmail is not null)
            return porEmail.Id;

        throw new AuthenticationFailureException(
            "Aluno não vinculado ao login. Conclua o primeiro acesso ou verifique o e-mail na base acadêmica.");
    }

    private async Task<EstudanteAcademicoEntity?> BuscarEstudantePorEmailAsync(string emailNorm, CancellationToken cancellationToken)
    {
        var list = await _db.Estudantes.Where(e => e.Email != null).ToListAsync(cancellationToken);

        return list.FirstOrDefault(e => EmailsIguais(e.Email, emailNorm));
    }

    private async Task<EstudanteAcademicoEntity?> BuscarEstudantePorCpfAsync(string cpf, CancellationToken cancellationToken)
    {
        var digitos = SomenteDigitos(cpf);
        if (digitos.Length == 0)
            return null;

        var list = await _db.Estudantes.ToListAsync(cancellationToken);
        return list.FirstOrDefault(e => SomenteDigitos(e.Cpf) == digitos);
    }

    private async Task<EstudanteAcademicoEntity> BuscarEstudantePorCpfEEmailAcademicoAsync(
        string cpf,
        string emailNorm,
        CancellationToken cancellationToken)
    {
        var estudante = await BuscarEstudantePorCpfAsync(cpf, cancellationToken)
                        ?? throw new NotFoundException("Aluno não encontrado para o CPF informado.");

        if (!EmailsIguais(estudante.Email, emailNorm))
            throw new NotFoundException("O e-mail informado não confere com o cadastro deste CPF.");

        return estudante;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static bool EmailsIguais(string? a, string b) =>
        string.Equals(NormalizeEmail(a ?? string.Empty), b, StringComparison.Ordinal);

    private static string SomenteDigitos(string? s) =>
        string.IsNullOrEmpty(s) ? string.Empty : new string(s.Where(char.IsDigit).ToArray());
}
