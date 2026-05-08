using THEONEEAD.Domain.Common;
using THEONEEAD.Domain.Exceptions;

namespace THEONEEAD.Domain.Entities;

/// <summary>Configuração EAD vinculada 1:1 a um curso do sistema acadêmico (cursos.tipo_curso = 2).</summary>
public sealed class CursoEad : Entity<int>
{
    public int CursoId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public bool Sequencial { get; private set; }

    private CursoEad()
    {
    }

    public static CursoEad Criar(int cursoId, string nome, bool sequencial)
    {
        if (cursoId <= 0) throw new DomainException("CursoId inválido.");
        if (string.IsNullOrWhiteSpace(nome)) throw new DomainException("Nome do curso EAD é obrigatório.");

        return new CursoEad
        {
            CursoId = cursoId,
            Nome = nome.Trim(),
            Sequencial = sequencial
        };
    }

    public void Atualizar(string nome, bool sequencial)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new DomainException("Nome do curso EAD é obrigatório.");
        Nome = nome.Trim();
        Sequencial = sequencial;
    }

    internal void DefinirId(int id) => Id = id;
}
