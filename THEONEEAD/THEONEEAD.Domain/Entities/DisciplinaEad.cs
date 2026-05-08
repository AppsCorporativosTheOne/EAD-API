using THEONEEAD.Domain.Common;
using THEONEEAD.Domain.Exceptions;

namespace THEONEEAD.Domain.Entities;

public sealed class DisciplinaEad : Entity<int>
{
    private readonly List<Conteudo> _conteudos = new();

    public int CursoEadId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public int Ordem { get; private set; }

    public IReadOnlyCollection<Conteudo> Conteudos => _conteudos.AsReadOnly();

    private DisciplinaEad()
    {
    }

    public static DisciplinaEad Criar(int cursoEadId, string nome, int ordem)
    {
        if (cursoEadId <= 0) throw new DomainException("CursoEadId inválido.");
        if (string.IsNullOrWhiteSpace(nome)) throw new DomainException("Nome da disciplina é obrigatório.");
        if (ordem < 0) throw new DomainException("Ordem não pode ser negativa.");

        return new DisciplinaEad
        {
            CursoEadId = cursoEadId,
            Nome = nome.Trim(),
            Ordem = ordem
        };
    }

    public void Atualizar(string nome, int ordem)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new DomainException("Nome da disciplina é obrigatório.");
        if (ordem < 0) throw new DomainException("Ordem não pode ser negativa.");
        Nome = nome.Trim();
        Ordem = ordem;
    }

    internal void DefinirId(int id) => Id = id;

    internal void DefinirCursoEadId(int cursoEadId) => CursoEadId = cursoEadId;

    public Conteudo AdicionarConteudo(
        string titulo,
        Enums.TipoConteudo tipo,
        int ordem,
        string? urlVideo,
        string? urlSlides,
        string? conteudoTexto,
        int? duracaoSegundos)
    {
        var c = Conteudo.Criar(Id, titulo, tipo, ordem, urlVideo, urlSlides, conteudoTexto, duracaoSegundos);
        _conteudos.Add(c);
        return c;
    }
}
