using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Tarefas.Correcao.Dtos;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Tarefas.Correcao.Queries.ListarEntregasParaCorrecao;

public sealed record ListarEntregasParaCorrecaoQuery(
    bool? ApenasPendentes,
    int? CursoAcademicoId,
    int? ConteudoId,
    int? EstudanteId,
    int Limite) : IRequest<IReadOnlyList<TarefaEntregaCorrecaoItemDto>>;

public sealed class ListarEntregasParaCorrecaoQueryHandler : IRequestHandler<ListarEntregasParaCorrecaoQuery, IReadOnlyList<TarefaEntregaCorrecaoItemDto>>
{
    private readonly ITarefaEntregaRepository _entregas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly ICursoEadRepository _cursosEad;

    public ListarEntregasParaCorrecaoQueryHandler(
        ITarefaEntregaRepository entregas,
        IConteudoRepository conteudos,
        IDisciplinaEadRepository disciplinas,
        ICursoEadRepository cursosEad)
    {
        _entregas = entregas;
        _conteudos = conteudos;
        _disciplinas = disciplinas;
        _cursosEad = cursosEad;
    }

    public async Task<IReadOnlyList<TarefaEntregaCorrecaoItemDto>> Handle(ListarEntregasParaCorrecaoQuery request, CancellationToken cancellationToken)
    {
        var limite = request.Limite <= 0 ? 100 : request.Limite;
        var rows = await _entregas.ListarEntregasParaCorrecaoAsync(
            request.ApenasPendentes,
            request.CursoAcademicoId,
            request.ConteudoId,
            request.EstudanteId,
            limite,
            cancellationToken);

        var cacheConteudo = new Dictionary<int, Conteudo?>();
        var cacheDisciplina = new Dictionary<int, DisciplinaEad?>();
        var cacheCursoEad = new Dictionary<int, CursoEad?>();

        var list = new List<TarefaEntregaCorrecaoItemDto>();
        foreach (var e in rows)
        {
            if (string.IsNullOrEmpty(e.Id))
                continue;

            if (!cacheConteudo.TryGetValue(e.ConteudoId, out var conteudo))
            {
                conteudo = await _conteudos.ObterPorIdAsync(e.ConteudoId, cancellationToken);
                cacheConteudo[e.ConteudoId] = conteudo;
            }

            DisciplinaEad? disciplina = null;
            CursoEad? cursoEad = null;
            if (conteudo is not null)
            {
                if (!cacheDisciplina.TryGetValue(conteudo.DisciplinaEadId, out disciplina))
                {
                    disciplina = await _disciplinas.ObterPorIdAsync(conteudo.DisciplinaEadId, cancellationToken);
                    cacheDisciplina[conteudo.DisciplinaEadId] = disciplina;
                }

                if (disciplina is not null && !cacheCursoEad.TryGetValue(disciplina.CursoEadId, out cursoEad))
                {
                    cursoEad = await _cursosEad.ObterPorIdAsync(disciplina.CursoEadId, cancellationToken);
                    cacheCursoEad[disciplina.CursoEadId] = cursoEad;
                }
            }

            var pendente = e.PendenteCorrecao != false;

            list.Add(new TarefaEntregaCorrecaoItemDto(
                e.Id,
                e.EstudanteId,
                e.ConteudoId,
                e.CursoAcademicoId,
                cursoEad?.Id,
                cursoEad?.Nome,
                disciplina?.Id,
                disciplina?.Nome,
                conteudo?.Titulo,
                e.Observacao,
                e.UrlArquivo,
                e.EntregueEm,
                pendente,
                e.Nota,
                e.ComentarioCorrecao,
                e.AvaliadoEm,
                e.AvaliadoPor));
        }

        return list;
    }
}
