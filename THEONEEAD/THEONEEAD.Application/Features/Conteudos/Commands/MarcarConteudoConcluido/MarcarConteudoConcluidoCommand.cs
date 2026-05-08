using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Services;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Conteudos.Commands.MarcarConteudoConcluido;

public sealed record MarcarConteudoConcluidoCommand(int CursoEadId, int ConteudoId) : IRequest<Unit>;

public sealed class MarcarConteudoConcluidoCommandHandler : IRequestHandler<MarcarConteudoConcluidoCommand, Unit>
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDependenciaRepository _dependencias;
    private readonly IProgressoAlunoRepository _progresso;
    private readonly IAcademicReadRepository _academic;

    public MarcarConteudoConcluidoCommandHandler(
        ICurrentUserService currentUser,
        ICursoEadRepository cursoEad,
        IDisciplinaEadRepository disciplinas,
        IConteudoRepository conteudos,
        IDependenciaRepository dependencias,
        IProgressoAlunoRepository progresso,
        IAcademicReadRepository academic)
    {
        _currentUser = currentUser;
        _cursoEad = cursoEad;
        _disciplinas = disciplinas;
        _conteudos = conteudos;
        _dependencias = dependencias;
        _progresso = progresso;
        _academic = academic;
    }

    public async Task<Unit> Handle(MarcarConteudoConcluidoCommand request, CancellationToken cancellationToken)
    {
        var estudanteId = _currentUser.EstudanteId ?? throw new InvalidOperationException("Estudante não identificado.");

        var ce = await _cursoEad.ObterPorIdAsync(request.CursoEadId, cancellationToken)
                 ?? throw new NotFoundException("Curso EAD não encontrado.");

        var matriculas = await _academic.ListarMatriculasEadDoEstudanteAsync(estudanteId, cancellationToken);
        if (matriculas.All(m => m.CursoAcademicoId != ce.CursoId))
            throw new ForbiddenAccessException("Estudante não matriculado neste curso.");

        var conteudo = await _conteudos.ObterPorIdAsync(request.ConteudoId, cancellationToken)
                       ?? throw new NotFoundException("Conteúdo não encontrado.");

        var disciplina = await _disciplinas.ObterPorIdAsync(conteudo.DisciplinaEadId, cancellationToken)
                         ?? throw new NotFoundException("Disciplina não encontrada.");

        if (disciplina.CursoEadId != ce.Id)
            throw new ForbiddenAccessException("Conteúdo não pertence ao curso informado.");

        var deps = await _dependencias.ListarPorCursoEadAsync(ce.Id, cancellationToken);
        var disciplinas = await _disciplinas.ListarPorCursoEadIdAsync(ce.Id, cancellationToken);

        var conteudosPorDisciplina = new Dictionary<int, IReadOnlyList<Conteudo>>();
        foreach (var d in disciplinas)
        {
            var cnt = await _conteudos.ListarPorDisciplinaEadIdAsync(d.Id, cancellationToken);
            conteudosPorDisciplina[d.Id] = cnt;
        }

        var prog = await _progresso.ObterAsync(estudanteId, ce.CursoId, cancellationToken);
        var concluidosPorDisciplina = BuildMapaConcluidos(prog);
        var concluidosGlobal = new HashSet<int>(concluidosPorDisciplina.SelectMany(kvp => kvp.Value));

        var disciplinasCompletas = AcessoEadCalculator.DisciplinasCompletas(conteudosPorDisciplina, concluidosPorDisciplina);
        var disciplinaBloqueada = AcessoEadCalculator.DisciplinaBloqueada(disciplina.Id, deps, disciplinasCompletas);
        var bloqueado = AcessoEadCalculator.ConteudoBloqueado(conteudo, disciplina.Id, disciplinaBloqueada, deps, concluidosGlobal);

        if (bloqueado)
            throw new ForbiddenAccessException("Conteúdo bloqueado até concluir dependências.");

        await _progresso.MarcarConteudoConcluidoAsync(estudanteId, ce.CursoId, disciplina.Id, conteudo.Id, cancellationToken);

        return Unit.Value;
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
