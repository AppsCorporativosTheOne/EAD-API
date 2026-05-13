using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Tarefas.Correcao.Dtos;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Tarefas.Correcao.Queries.ObterEntregaParaCorrecao;

public sealed record ObterEntregaParaCorrecaoQuery(string EntregaId) : IRequest<TarefaEntregaCorrecaoItemDto>;

public sealed class ObterEntregaParaCorrecaoQueryHandler : IRequestHandler<ObterEntregaParaCorrecaoQuery, TarefaEntregaCorrecaoItemDto>
{
    private readonly ITarefaEntregaRepository _entregas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly ICursoEadRepository _cursosEad;

    public ObterEntregaParaCorrecaoQueryHandler(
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

    public async Task<TarefaEntregaCorrecaoItemDto> Handle(ObterEntregaParaCorrecaoQuery request, CancellationToken cancellationToken)
    {
        var e = await _entregas.ObterEntregaPorIdAsync(request.EntregaId, cancellationToken)
                ?? throw new NotFoundException("Entrega não encontrada.");

        Conteudo? conteudo = await _conteudos.ObterPorIdAsync(e.ConteudoId, cancellationToken);
        DisciplinaEad? disciplina = null;
        CursoEad? cursoEad = null;
        if (conteudo is not null)
        {
            disciplina = await _disciplinas.ObterPorIdAsync(conteudo.DisciplinaEadId, cancellationToken);
            if (disciplina is not null)
                cursoEad = await _cursosEad.ObterPorIdAsync(disciplina.CursoEadId, cancellationToken);
        }

        var pendente = e.PendenteCorrecao != false;

        return new TarefaEntregaCorrecaoItemDto(
            e.Id!,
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
            e.AvaliadoPor);
    }
}
