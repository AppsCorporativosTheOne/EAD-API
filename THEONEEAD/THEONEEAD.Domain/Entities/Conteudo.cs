using THEONEEAD.Domain.Common;
using THEONEEAD.Domain.Enums;
using THEONEEAD.Domain.Exceptions;

namespace THEONEEAD.Domain.Entities;

public sealed class Conteudo : Entity<int>
{
    public int DisciplinaEadId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public TipoConteudo Tipo { get; private set; }
    public string? UrlVideo { get; private set; }
    public string? UrlSlides { get; private set; }
    public string? ConteudoTexto { get; private set; }
    public int Ordem { get; private set; }
    public int? DuracaoSegundos { get; private set; }

    private Conteudo()
    {
    }

    public static Conteudo Criar(
        int disciplinaEadId,
        string titulo,
        TipoConteudo tipo,
        int ordem,
        string? urlVideo,
        string? urlSlides,
        string? conteudoTexto,
        int? duracaoSegundos)
    {
        if (disciplinaEadId <= 0) throw new DomainException("DisciplinaEadId inválido.");
        if (string.IsNullOrWhiteSpace(titulo)) throw new DomainException("Título é obrigatório.");
        if (ordem < 0) throw new DomainException("Ordem não pode ser negativa.");

        ValidarPorTipo(tipo, urlVideo, urlSlides, conteudoTexto, duracaoSegundos);

        return new Conteudo
        {
            DisciplinaEadId = disciplinaEadId,
            Titulo = titulo.Trim(),
            Tipo = tipo,
            Ordem = ordem,
            UrlVideo = urlVideo?.Trim(),
            UrlSlides = urlSlides?.Trim(),
            ConteudoTexto = conteudoTexto,
            DuracaoSegundos = duracaoSegundos
        };
    }

    public void Atualizar(
        string titulo,
        TipoConteudo tipo,
        int ordem,
        string? urlVideo,
        string? urlSlides,
        string? conteudoTexto,
        int? duracaoSegundos)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new DomainException("Título é obrigatório.");
        if (ordem < 0) throw new DomainException("Ordem não pode ser negativa.");
        ValidarPorTipo(tipo, urlVideo, urlSlides, conteudoTexto, duracaoSegundos);

        Titulo = titulo.Trim();
        Tipo = tipo;
        Ordem = ordem;
        UrlVideo = urlVideo?.Trim();
        UrlSlides = urlSlides?.Trim();
        ConteudoTexto = conteudoTexto;
        DuracaoSegundos = duracaoSegundos;
    }

    internal void DefinirId(int id) => Id = id;

    internal void DefinirDisciplinaEadId(int disciplinaEadId) => DisciplinaEadId = disciplinaEadId;

    /// <summary>
    /// Regra de acesso: todas as dependências informadas (origem → este conteúdo) devem estar concluídas.
    /// </summary>
    public bool PodeSerAcessado(
        IReadOnlySet<int> conteudosConcluidos,
        IReadOnlySet<int> disciplinasConcluidas,
        IReadOnlyList<Dependencia> dependenciasDesteConteudo)
    {
        foreach (var dep in dependenciasDesteConteudo)
        {
            if (dep.Tipo != TipoDependencia.Conteudo || dep.DestinoId != Id) continue;
            if (!conteudosConcluidos.Contains(dep.OrigemId)) return false;
        }

        return true;
    }

    private static void ValidarPorTipo(
        TipoConteudo tipo,
        string? urlVideo,
        string? urlSlides,
        string? conteudoTexto,
        int? duracaoSegundos)
    {
        switch (tipo)
        {
            case TipoConteudo.Video:
                if (string.IsNullOrWhiteSpace(urlVideo))
                    throw new DomainException("Url do vídeo é obrigatória para conteúdo do tipo vídeo.");
                break;
            case TipoConteudo.Slide:
                if (string.IsNullOrWhiteSpace(urlSlides))
                    throw new DomainException("Url dos slides é obrigatória para conteúdo do tipo slide.");
                break;
            case TipoConteudo.Texto:
                if (string.IsNullOrWhiteSpace(conteudoTexto))
                    throw new DomainException("Texto é obrigatório para conteúdo do tipo texto.");
                break;
            case TipoConteudo.Tarefa:
                break;
            default:
                throw new DomainException("Tipo de conteúdo não suportado.");
        }
    }
}
