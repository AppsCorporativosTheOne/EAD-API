namespace THEONEEAD.Application.Auth;

/// <summary>Valores de <c>usuarios_ead.perfil</c> (tinyint) e claims JWT.</summary>
public static class EadPerfilCodigos
{
    public const byte Professor = 1;
    public const byte Aluno = 2;
    public const byte Administrador = 3;
}

public static class EadAuthRoles
{
    public const string Professor = "professor";
    public const string Aluno = "aluno";
    public const string Administrador = "administrador";

    /// <summary>Autorização em rotas de aluno (cursos, tarefas, fórum, progresso).</summary>
    public const string AlunoOuProfessor = "aluno,professor";

    /// <summary>Leitura do calendário institucional.</summary>
    public const string TodosEadAutenticados = "aluno,professor,administrador";

    /// <summary>Correção de entregas de tarefas (MongoDB).</summary>
    public const string ProfessorOuAdministrador = "professor,administrador";

    public static string ParaNomeRole(byte perfil) =>
        perfil switch
        {
            EadPerfilCodigos.Professor => Professor,
            EadPerfilCodigos.Administrador => Administrador,
            EadPerfilCodigos.Aluno => Aluno,
            _ => Aluno
        };
}
