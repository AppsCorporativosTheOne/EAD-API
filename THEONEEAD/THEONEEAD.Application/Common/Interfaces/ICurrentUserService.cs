namespace THEONEEAD.Application.Common.Interfaces;

/// <summary>Usuário autenticado (após JWT). Até lá: desenvolvimento via header configurável.</summary>
public interface ICurrentUserService
{
    /// <summary>Identificador do estudante no sistema acadêmico (estudantes.id).</summary>
    int? EstudanteId { get; }

    /// <summary>E-mail de login (JWT) quando autenticado.</summary>
    string? LoginEmail { get; }
}
