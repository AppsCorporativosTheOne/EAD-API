namespace THEONEEAD.Application.Common.Interfaces;

/// <summary>Usuário autenticado (após JWT). Até lá: desenvolvimento via header configurável.</summary>
public interface ICurrentUserService
{
    /// <summary>Identificador do estudante no sistema acadêmico (estudantes.id).</summary>
    int? EstudanteId { get; }

    /// <summary>E-mail de login (JWT) quando autenticado.</summary>
    string? LoginEmail { get; }

    /// <summary>Perfil EAD: <c>aluno</c>, <c>professor</c> ou <c>administrador</c> (claim <c>ead_role</c>).</summary>
    string? EadRole { get; }
}
