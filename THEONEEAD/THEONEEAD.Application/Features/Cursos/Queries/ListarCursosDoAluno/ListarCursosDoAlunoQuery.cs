using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cursos.Dtos;
using THEONEEAD.Application.Services;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Cursos.Queries.ListarCursosDoAluno;

public sealed record ListarCursosDoAlunoQuery : IRequest<IReadOnlyList<CursoListagemDto>>;

public sealed class ListarCursosDoAlunoQueryHandler : IRequestHandler<ListarCursosDoAlunoQuery, IReadOnlyList<CursoListagemDto>>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAcademicReadRepository _academic;
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IProgressoAlunoRepository _progresso;

    public ListarCursosDoAlunoQueryHandler(
        ICurrentUserService currentUser,
        IAcademicReadRepository academic,
        ICursoEadRepository cursoEad,
        IDisciplinaEadRepository disciplinas,
        IConteudoRepository conteudos,
        IProgressoAlunoRepository progresso)
    {
        _currentUser = currentUser;
        _academic = academic;
        _cursoEad = cursoEad;
        _disciplinas = disciplinas;
        _conteudos = conteudos;
        _progresso = progresso;
    }

    public async Task<IReadOnlyList<CursoListagemDto>> Handle(ListarCursosDoAlunoQuery request, CancellationToken cancellationToken)
    {
        var estudanteId = _currentUser.EstudanteId ?? throw new InvalidOperationException("Estudante não identificado.");

        var matriculas = await _academic.ListarMatriculasEadDoEstudanteAsync(estudanteId, cancellationToken);
        var result = new List<CursoListagemDto>();

        foreach (var m in matriculas)
        {
            var ce = await _cursoEad.ObterPorCursoAcademicoIdAsync(m.CursoAcademicoId, cancellationToken);
            if (ce is null) continue;

            var disciplinas = await _disciplinas.ListarPorCursoEadIdAsync(ce.Id, cancellationToken);
            var conteudosPorDisciplina = new Dictionary<int, IReadOnlyList<Conteudo>>();
            foreach (var d in disciplinas)
            {
                var cnt = await _conteudos.ListarPorDisciplinaEadIdAsync(d.Id, cancellationToken);
                conteudosPorDisciplina[d.Id] = cnt;
            }

            var prog = await _progresso.ObterAsync(estudanteId, m.CursoAcademicoId, cancellationToken);
            var concluidos = BuildMapaConcluidos(prog);

            var pct = AcessoEadCalculator.PercentualCurso(conteudosPorDisciplina, concluidos);

            result.Add(new CursoListagemDto(
                ce.Id,
                m.CursoAcademicoId,
                ce.Nome,
                pct));
        }

        return result;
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
