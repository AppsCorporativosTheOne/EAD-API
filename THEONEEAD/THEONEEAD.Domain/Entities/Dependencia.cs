using THEONEEAD.Domain.Common;
using THEONEEAD.Domain.Enums;
using THEONEEAD.Domain.Exceptions;

namespace THEONEEAD.Domain.Entities;

/// <summary>
/// Origem deve estar concluída antes do Destino ser liberado.
/// </summary>
public sealed class Dependencia : Entity<int>
{
    public int OrigemId { get; private set; }
    public int DestinoId { get; private set; }
    public TipoDependencia Tipo { get; private set; }

    private Dependencia()
    {
    }

    public static Dependencia CriarDisciplina(int origemDisciplinaId, int destinoDisciplinaId)
    {
        Validar(origemDisciplinaId, destinoDisciplinaId);
        return new Dependencia
        {
            OrigemId = origemDisciplinaId,
            DestinoId = destinoDisciplinaId,
            Tipo = TipoDependencia.Disciplina
        };
    }

    public static Dependencia CriarConteudo(int origemConteudoId, int destinoConteudoId)
    {
        Validar(origemConteudoId, destinoConteudoId);
        return new Dependencia
        {
            OrigemId = origemConteudoId,
            DestinoId = destinoConteudoId,
            Tipo = TipoDependencia.Conteudo
        };
    }

    private static void Validar(int origemId, int destinoId)
    {
        if (origemId <= 0 || destinoId <= 0) throw new DomainException("Ids de dependência inválidos.");
        if (origemId == destinoId) throw new DomainException("Dependência não pode referenciar o mesmo recurso como origem e destino.");
    }

    internal void DefinirId(int id) => Id = id;

    /// <summary>
    /// Disciplina destino só inicia se disciplina origem estiver 100% concluída (regra de negócio da aplicação).
    /// </summary>
    public bool DisciplinaDestinoLiberada(IReadOnlySet<int> disciplinasCompletas)
    {
        if (Tipo != TipoDependencia.Disciplina) return true;
        return disciplinasCompletas.Contains(OrigemId);
    }

    public bool ConteudoDestinoLiberado(IReadOnlySet<int> conteudosConcluidos)
    {
        if (Tipo != TipoDependencia.Conteudo) return true;
        return conteudosConcluidos.Contains(OrigemId);
    }
}
