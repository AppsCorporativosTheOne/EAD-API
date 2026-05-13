using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cursos.Dtos;
using THEONEEAD.Application.Services;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Admin.Queries.ObterCursoEadParaAdmin;

public sealed record ObterCursoEadParaAdminQuery(int CursoEadId) : IRequest<CursoDetalheDto>;

public sealed class ObterCursoEadParaAdminQueryHandler : IRequestHandler<ObterCursoEadParaAdminQuery, CursoDetalheDto>
{
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDependenciaRepository _dependencias;

    public ObterCursoEadParaAdminQueryHandler(
        ICursoEadRepository cursoEad,
        IDisciplinaEadRepository disciplinas,
        IConteudoRepository conteudos,
        IDependenciaRepository dependencias)
    {
        _cursoEad = cursoEad;
        _disciplinas = disciplinas;
        _conteudos = conteudos;
        _dependencias = dependencias;
    }

    public async Task<CursoDetalheDto> Handle(ObterCursoEadParaAdminQuery request, CancellationToken cancellationToken)
    {
        var ce = await _cursoEad.ObterPorIdAsync(request.CursoEadId, cancellationToken)
                 ?? throw new NotFoundException("Curso EAD não encontrado.");

        var disciplinas = await _disciplinas.ListarPorCursoEadIdAsync(ce.Id, cancellationToken);
        var deps = await _dependencias.ListarPorCursoEadAsync(ce.Id, cancellationToken);

        var conteudosPorDisciplina = new Dictionary<int, IReadOnlyList<Conteudo>>();
        foreach (var d in disciplinas)
        {
            var cnt = await _conteudos.ListarPorDisciplinaEadIdAsync(d.Id, cancellationToken);
            conteudosPorDisciplina[d.Id] = cnt;
        }

        var concluidosPorDisciplina = new Dictionary<int, HashSet<int>>();
        var concluidosGlobal = new HashSet<int>();
        var disciplinasCompletas = AcessoEadCalculator.DisciplinasCompletas(conteudosPorDisciplina, concluidosPorDisciplina);

        var disciplinasDto = new List<DisciplinaDetalheDto>();
        foreach (var d in disciplinas.OrderBy(x => x.Ordem))
        {
            var listaConteudos = conteudosPorDisciplina[d.Id].OrderBy(x => x.Ordem).ToList();
            var disciplinaBloqueada = AcessoEadCalculator.DisciplinaBloqueada(d.Id, deps, disciplinasCompletas);

            var conteudosDto = new List<ConteudoDetalheDto>();
            foreach (var c in listaConteudos)
            {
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
                    Concluido = false,
                    DataConclusao = null
                });
            }

            var pctDisc = listaConteudos.Count == 0 ? 100m : 0m;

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

        return new CursoDetalheDto
        {
            CursoEadId = ce.Id,
            CursoAcademicoId = ce.CursoId,
            Nome = ce.Nome,
            Sequencial = ce.Sequencial,
            Percentual = pctCurso,
            Disciplinas = disciplinasDto,
            Progresso = null
        };
    }
}
