using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using THEONEEAD.Application.Auth;

namespace THEONEEAD.API.Controllers;

[ApiController]
[Route("auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthenticationService _auth;

    public AuthController(IAuthenticationService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AutenticacaoResponseDto>> Login([FromBody] AutenticacaoRequestDto request, CancellationToken cancellationToken)
    {
        var response = await _auth.LoginAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("esqueci-senha")]
    public async Task<ActionResult<AuthOperacaoOkResponse>> EsqueciSenha([FromBody] EsqueciSenhaRequest request, CancellationToken cancellationToken)
    {
        var token = await _auth.EsqueciSenhaAsync(request, cancellationToken);
        return Ok(new AuthOperacaoOkResponse
        {
            StatusCodeResponse = 201,
            Message = "Solicitação realizada.",
            Token = token
        });
    }

    [HttpPost("primeiro-acesso")]
    public async Task<ActionResult<AuthOperacaoOkResponse>> PrimeiroAcesso([FromBody] PrimeiroAcessoRequest request, CancellationToken cancellationToken)
    {
        var token = await _auth.PrimeiroAcessoAsync(request, cancellationToken);
        return Ok(new AuthOperacaoOkResponse
        {
            StatusCodeResponse = 201,
            Message = "Foi enviado um email para confirmação do acesso.",
            Token = token
        });
    }

    [HttpPost("validar-codigo")]
    public async Task<ActionResult<AuthOperacaoOkResponse>> ValidarCodigo([FromBody] ValidarCodigoRequest request, CancellationToken cancellationToken)
    {
        await _auth.ValidarCodigoPrimeiroAcessoAsync(request, cancellationToken);
        return Ok(new AuthOperacaoOkResponse
        {
            StatusCodeResponse = 201,
            Message = "Login ativado com sucesso.",
            Token = null
        });
    }

    [HttpPost("trocar-senha")]
    public async Task<ActionResult<AuthOperacaoOkResponse>> TrocarSenha([FromBody] TrocarSenhaRequest request, CancellationToken cancellationToken)
    {
        await _auth.TrocarSenhaAsync(request, cancellationToken);
        return Ok(new AuthOperacaoOkResponse
        {
            StatusCodeResponse = 201,
            Message = "Senha modificada com sucesso.",
            Token = null
        });
    }
}
