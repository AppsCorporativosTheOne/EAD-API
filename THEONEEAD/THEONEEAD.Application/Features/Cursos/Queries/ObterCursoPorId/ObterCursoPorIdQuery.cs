using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cursos.Dtos;
using THEONEEAD.Application.Services;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Cursos.Queries.ObterCursoPorId;

public sealed record ObterCursoPorIdQuery(int CursoEadId) : IRequest<CursoDetalheDto>;

public sealed class ObterCursoPorIdQueryHandler : IRequestHandler<ObterCursoPorIdQuery, CursoDetalheDto>
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDependenciaRepository _dependencias;
    private readonly IProgressoAlunoRepository _progresso;
    private readonly IAcademicReadRepository _academic;

    public ObterCursoPorIdQueryHandler(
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

    public async Task<CursoDetalheDto> Handle(ObterCursoPorIdQuery request, CancellationToken cancellationToken)
    {
        var estudanteId = _currentUser.EstudanteId ?? throw new InvalidOperationException("Estudante não identificado.");

        var ce = await _cursoEad.ObterPorIdAsync(request.CursoEadId, cancellationToken)
                 ?? throw new NotFoundException("Curso EAD não encontrado.");

        var matriculas = await _academic.ListarMatriculasEadDoEstudanteAsync(estudanteId, cancellationToken);
        if (matriculas.All(m => m.CursoAcademicoId != ce.CursoId))
            throw new ForbiddenAccessException("Estudante não matriculado neste curso.");

        var disciplinas = await _disciplinas.ListarPorCursoEadIdAsync(ce.Id, cancellationToken);
        var deps = await _dependencias.ListarPorCursoEadAsync(ce.Id, cancellationToken);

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

        var disciplinasDto = new List<DisciplinaDetalheDto>();
        foreach (var d in disciplinas.OrderBy(x => x.Ordem))
        {
            var listaConteudos = conteudosPorDisciplina[d.Id].OrderBy(x => x.Ordem).ToList();
            var disciplinaBloqueada = AcessoEadCalculator.DisciplinaBloqueada(d.Id, deps, disciplinasCompletas);

            var doneNoDisc = concluidosPorDisciplina.GetValueOrDefault(d.Id) ?? new HashSet<int>();
            var pctDisc = listaConteudos.Count == 0
                ? 100m
                : Math.Round(100m * listaConteudos.Count(c => doneNoDisc.Contains(c.Id)) / listaConteudos.Count, 2);

            var conteudosDto = new List<ConteudoDetalheDto>();
            foreach (var c in listaConteudos)
            {
                var progItem = prog?.Disciplinas.FirstOrDefault(x => x.DisciplinaId == d.Id)?.Conteudos.FirstOrDefault(x => x.ConteudoId == c.Id);
                var bloqueado = AcessoEadCalculator.ConteudoBloqueado(c, d.Id, disciplinaBloqueada, deps, concluidosGlobal);

                conteudosDto.Add(new ConteudoDetalheDto
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Tipo = c.Tipo.ToString().ToLowerInvariant(),
                    UrlVideo = bloqueado ? null : c.UrlVideo,
                    UrlSlides = bloqueado ? null : c.UrlSlides,
                    ConteudoTexto = bloqueado ? null : c.ConteudoTexto,
                    Ordem = c.Ordem,
                    DuracaoSegundos = c.DuracaoSegundos,
                    Bloqueado = bloqueado,
                    Concluido = progItem?.Concluido ?? false,
                    DataConclusao = progItem?.DataConclusao
                });
            }

            disciplinasDto.Add(new DisciplinaDetalheDto
            {
                Id = d.Id,
                Nome = d.Nome,
                Ordem = d.Ordem,
                Percentual = pctDisc,
                Bloqueada = disciplinaBloqueada,
                Conteudos = conteudosDto
            });
        }

        var pctCurso = AcessoEadCalculator.PercentualCurso(conteudosPorDisciplina, concluidosPorDisciplina);

        ProgressoAlunoDetalheDto? progressoDto = null;
        if (prog is not null)
        {
            progressoDto = new ProgressoAlunoDetalheDto
            {
                AlunoId = prog.AlunoId,
                CursoAcademicoId = prog.CursoId,
                Disciplinas = prog.Disciplinas.Select(dp => new DisciplinaProgressoDetalheDto
                {
                    DisciplinaId = dp.DisciplinaId,
                    Percentual = dp.Percentual,
                    Conteudos = dp.Conteudos.Select(cp => new ConteudoProgressoDetalheDto
                    {
                        ConteudoId = cp.ConteudoId,
                        Concluido = cp.Concluido,
                        DataConclusao = cp.DataConclusao
                    }).ToList()
                }).ToList()
            };
        }

        return new CursoDetalheDto
        {
            CursoEadId = ce.Id,
            CursoAcademicoId = ce.CursoId,
            Nome = ce.Nome,
            Sequencial = ce.Sequencial,
            Percentual = pctCurso,
            Disciplinas = disciplinasDto,
            Progresso = progressoDto
        };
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
