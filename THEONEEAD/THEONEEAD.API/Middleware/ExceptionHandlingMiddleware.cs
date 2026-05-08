using System.Net;
using System.Text.Json;
using FluentValidation;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Domain.Exceptions;

namespace THEONEEAD.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado");
            await WriteProblemAsync(context, ex);
        }
    }

    private static Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var (status, title, detail) = ex switch
        {
            NotFoundException nf => (HttpStatusCode.NotFound, "Não encontrado", nf.Message),
            AuthenticationFailureException auth => (HttpStatusCode.Unauthorized, "Autenticação", auth.Message),
            ForbiddenAccessException fb => (HttpStatusCode.Forbidden, "Acesso negado", fb.Message),
            DomainException de => (HttpStatusCode.BadRequest, "Regra de domínio", de.Message),
            ValidationException ve => (HttpStatusCode.BadRequest, "Validação", string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),
            InvalidOperationException io => (HttpStatusCode.BadRequest, "Operação inválida", io.Message),
            _ => (HttpStatusCode.InternalServerError, "Erro interno", ex.Message)
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)status;

        var problem = new
        {
            type = "about:blank",
            title,
            status = (int)status,
            detail,
            traceId = context.TraceIdentifier
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
