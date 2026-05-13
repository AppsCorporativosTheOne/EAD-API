using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using THEONEEAD.Application.Common.Interfaces;

namespace THEONEEAD.Infrastructure.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    public int? EstudanteId
    {
        get
        {
            var estudanteClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("estudante_id")?.Value;
            if (int.TryParse(estudanteClaim, out var estudanteId) && estudanteId > 0)
                return estudanteId;

            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Estudante-Id"].FirstOrDefault();
            if (int.TryParse(header, out var headerId))
                return headerId;

            var dev = _configuration["Ead:DevEstudanteId"];
            return int.TryParse(dev, out var devId) ? devId : null;
        }
    }

    public string? LoginEmail =>
        _httpContextAccessor.HttpContext?.User?.FindFirst(JwtRegisteredClaimNames.Email)?.Value
        ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;

    public string? EadRole => _httpContextAccessor.HttpContext?.User?.FindFirst("ead_role")?.Value;
}
