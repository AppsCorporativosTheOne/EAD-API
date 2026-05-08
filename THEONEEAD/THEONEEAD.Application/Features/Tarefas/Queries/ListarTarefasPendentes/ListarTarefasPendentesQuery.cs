using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Services;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Tarefas.Queries.ListarTarefasPendentes;

public sealed record TarefaPendenteDto(
    int CursoEadId,
    int CursoAcademicoId,
    string NomeCurso,
    int DisciplinaEadId,
    string NomeDisciplina,
    int ConteudoId,
    string Titulo);

public sealed record ListarTarefasPendentesQuery : IRequest<IReadOnlyList<TarefaPendenteDto>>;

public sealed class ListarTarefasPendentesQueryHandler : IRequestHandler<ListarTarefasPendentesQuery, IReadOnlyList<TarefaPendenteDto>>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAcademicReadRepository _academic;
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDependenciaRepository _dependencias;
    private readonly IProgressoAlunoRepository _progresso;

    public ListarTarefasPendentesQueryHandler(
        ICurrentUserService currentUser,
        IAcademicReadRepository academic,
        ICursoEadRepository cursoEad,
        IDisciplinaEadRepository disciplinas,
        IConteudoRepository conteudos,
        IDependenciaRepository dependencias,
        IProgressoAlunoRepository progresso)
    {
        _currentUser = currentUser;
        _academic = academic;
        _cursoEad = cursoEad;
        _disciplinas = disciplinas;
        _conteudos = conteudos;
        _dependencias = dependencias;
        _progresso = progresso;
    }

    public async Task<IReadOnlyList<TarefaPendenteDto>> Handle(ListarTarefasPendentesQuery request, CancellationToken cancellationToken)
    {
        var estudanteId = _currentUser.EstudanteId ?? throw new InvalidOperationException("Estudante não identificado.");

        var matriculas = await _academic.ListarMatriculasEadDoEstudanteAsync(estudanteId, cancellationToken);
        var lista = new List<TarefaPendenteDto>();

        foreach (var m in matriculas)
        {
            var ce = await _cursoEad.ObterPorCursoAcademicoIdAsync(m.CursoAcademicoId, cancellationToken);
            if (ce is null) continue;

            var disciplinas = await _disciplinas.ListarPorCursoEadIdAsync(ce.Id, cancellationToken);
            var deps = await _dependencias.ListarPorCursoEadAsync(ce.Id, cancellationToken);

            var conteudosPorDisciplina = new Dictionary<int, IReadOnlyList<Conteudo>>();
            foreach (var d in disciplinas)
            {
                var cnt = await _conteudos.ListarPorDisciplinaEadIdAsync(d.Id, cancellationToken);
                conteudosPorDisciplina[d.Id] = cnt;
            }

            var prog = await _progresso.ObterAsync(estudanteId, m.CursoAcademicoId, cancellationToken);
            var concluidosPorDisciplina = BuildMapaConcluidos(prog);
            var concluidosGlobal = new HashSet<int>(concluidosPorDisciplina.SelectMany(kvp => kvp.Value));
            var disciplinasCompletas = AcessoEadCalculator.DisciplinasCompletas(conteudosPorDisciplina, concluidosPorDisciplina);

            foreach (var d in disciplinas)
            {
                var tarefas = conteudosPorDisciplina[d.Id].Where(c => c.Tipo == TipoConteudo.Tarefa).ToList();
                var disciplinaBloqueada = AcessoEadCalculator.DisciplinaBloqueada(d.Id, deps, disciplinasCompletas);

                foreach (var t in tarefas)
                {
                    if (concluidosGlobal.Contains(t.Id)) continue;

                    var bloqueado = AcessoEadCalculator.ConteudoBloqueado(t, d.Id, disciplinaBloqueada, deps, concluidosGlobal);
                    if (bloqueado) continue;

                    lista.Add(new TarefaPendenteDto(
                        ce.Id,
                        ce.CursoId,
                        ce.Nome,
                        d.Id,
                        d.Nome,
                        t.Id,
                        t.Titulo));
                }
            }
        }

        return lista;
    }

    private static Dictionary<int, HashSet<int>> BuildMapaConcluidos(AlunoCursoProgressoDto? prog)
    {
        var map = new Dictionary<int, HashSet<int>>();
        if (prog?.Disciplinas is null) return map;

        foreach (var d in prog.Disciplinas)
        {
            var set = new HashSet<int>();
            foreach (var c in d.Conteudos.Where(x => x.Concluido)) set.Add(c.ConteudoId);
            map[d.DisciplinaId] = set;
        }

        return map;
    }
}
