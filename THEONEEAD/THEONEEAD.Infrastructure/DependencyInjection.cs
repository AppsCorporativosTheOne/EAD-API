using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Security.Claims;
using System.Text;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Infrastructure.Auth;
using THEONEEAD.Infrastructure.Persistence.Ef;
using THEONEEAD.Infrastructure.Persistence.Ef.Repositories;
using THEONEEAD.Infrastructure.Persistence.Mongo;
using THEONEEAD.Infrastructure.Services;

namespace THEONEEAD.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var mysql = configuration.GetConnectionString("AcademicMySql")
                    ?? throw new InvalidOperationException("Connection string 'AcademicMySql' não configurada.");

        services.AddDbContext<AcademicMySqlDbContext>(options =>
            options.UseMySql(mysql, new MySqlServerVersion(new Version(8, 0, 36))));

        services.AddScoped<IUsuarioEadAdminRepository, UsuarioEadAdminRepository>();
        services.AddScoped<ICursoEadRepository, CursoEadRepository>();
        services.AddScoped<IDisciplinaEadRepository, DisciplinaEadRepository>();
        services.AddScoped<IConteudoRepository, ConteudoRepository>();
        services.AddScoped<IDependenciaRepository, DependenciaRepository>();
        services.AddScoped<IAcademicReadRepository, AcademicReadRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.Configure<MongoSettings>(configuration.GetSection("Mongo"));
        services.AddSingleton<IMongoClient>(sp =>
        {
            var opt = sp.GetRequiredService<IOptions<MongoSettings>>().Value;
            return new MongoClient(opt.ConnectionString);
        });

        services.AddScoped<IProgressoAlunoRepository, ProgressoAlunoMongoRepository>();
        services.AddScoped<IForumRepository, ForumMongoRepository>();
        services.AddScoped<ITarefaEntregaRepository, TarefaEntregaMongoRepository>();
        services.AddScoped<ICalendarioEventosRepository, CalendarioEventosMongoRepository>();

        services.AddScoped<ICobrancaRepository, CobrancaRepository>();
        services.AddScoped<ICobrancaCalendarioSincronizador, CobrancaCalendarioSincronizador>();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        RegistrarAutenticacao(services, configuration);

        return services;
    }

    private static void RegistrarAutenticacao(IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection("JwtSettings").Get<JwtSettings>()
                  ?? throw new InvalidOperationException("Seção 'JwtSettings' não configurada.");
        var email = configuration.GetSection("Email").Get<EmailSettings>()
                    ?? throw new InvalidOperationException("Seção 'Email' não configurada.");

        services.AddSingleton(jwt);
        services.AddSingleton(email);
        services.AddSingleton<IJwtIssuer, JwtIssuer>();
        services.AddScoped<IPasswordHasherEad, PasswordHasherBcrypt>();
        services.AddScoped<ICodigoNumericoAcesso, CodigoNumericoAcesso>();
        services.AddScoped<IEmailCodigoConfirmacao, EmailCodigoConfirmacaoService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(bearer =>
            {
                bearer.RequireHttpsMetadata = false;
                bearer.SaveToken = true;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    RoleClaimType = ClaimTypes.Role
                };
            });
    }
}
