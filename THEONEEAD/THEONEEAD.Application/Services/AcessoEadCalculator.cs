using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Services;

/// <summary>
/// Calcula bloqueios com base em dependências e progresso (MongoDB).
/// </summary>
public static class AcessoEadCalculator
{
    public static HashSet<int> DisciplinasCompletas(
        IReadOnlyDictionary<int, IReadOnlyList<Conteudo>> conteudosPorDisciplina,
        IReadOnlyDictionary<int, HashSet<int>> conteudosConcluidosPorDisciplina)
    {
        var set = new HashSet<int>();
        foreach (var (disciplinaId, conteudos) in conteudosPorDisciplina)
        {
            if (conteudos.Count == 0)
            {
                set.Add(disciplinaId);
                continue;
            }

            if (!conteudosConcluidosPorDisciplina.TryGetValue(disciplinaId, out var done)) continue;
            if (conteudos.All(c => done.Contains(c.Id))) set.Add(disciplinaId);
        }

        return set;
    }

    /// <summary>
    /// Disciplina bloqueada por dependência entre disciplinas (Destino depende de Origem).
    /// </summary>
    public static bool DisciplinaBloqueada(
        int disciplinaId,
        IReadOnlyList<Dependencia> dependenciasDisciplina,
        HashSet<int> disciplinasCompletas)
    {
        foreach (var d in dependenciasDisciplina)
        {
            if (d.Tipo != TipoDependencia.Disciplina || d.DestinoId != disciplinaId) continue;
            if (!disciplinasCompletas.Contains(d.OrigemId)) return true;
        }

        return false;
    }

    public static bool ConteudoBloqueado(
        Conteudo conteudo,
        int disciplinaId,
        bool disciplinaBloqueadaPorDependencia,
        IReadOnlyList<Dependencia> dependenciasConteudo,
        HashSet<int> conteudosConcluidosGlobal)
    {
        if (disciplinaBloqueadaPorDependencia) return true;

        foreach (var d in dependenciasConteudo)
        {
            if (d.Tipo != TipoDependencia.Conteudo || d.DestinoId != conteudo.Id) continue;
            if (!conteudosConcluidosGlobal.Contains(d.OrigemId)) return true;
        }

        return false;
    }

    public static decimal PercentualCurso(
        IReadOnlyDictionary<int, IReadOnlyList<Conteudo>> conteudosPorDisciplina,
        IReadOnlyDictionary<int, HashSet<int>> conteudosConcluidosPorDisciplina)
    {
        var total = 0;
        var ok = 0;
        foreach (var (disciplinaId, lista) in conteudosPorDisciplina)
        {
            foreach (var c in lista)
            {
                total++;
                if (conteudosConcluidosPorDisciplina.TryGetValue(disciplinaId, out var set) && set.Contains(c.Id))
                    ok++;
            }
        }

        if (total == 0) return 0;
        return Math.Round(100m * ok / total, 2);
    }
}
