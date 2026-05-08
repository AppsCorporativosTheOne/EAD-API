using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Tarefas.Commands.EntregarTarefa;

public sealed record EntregarTarefaCommand(int ConteudoId, string? Observacao, string? UrlArquivo) : IRequest<Unit>;

public sealed class EntregarTarefaCommandHandler : IRequestHandler<EntregarTarefaCommand, Unit>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IConteudoRepository _conteudos;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly ICursoEadRepository _cursoEad;
    private readonly IAcademicReadRepository _academic;
    private readonly ITarefaEntregaRepository _entregas;

    public EntregarTarefaCommandHandler(
        ICurrentUserService currentUser,
        IConteudoRepository conteudos,
        IDisciplinaEadRepository disciplinas,
        ICursoEadRepository cursoEad,
        IAcademicReadRepository academic,
        ITarefaEntregaRepository entregas)
    {
        _currentUser = currentUser;
        _conteudos = conteudos;
        _disciplinas = disciplinas;
        _cursoEad = cursoEad;
        _academic = academic;
        _entregas = entregas;
    }

    public async Task<Unit> Handle(EntregarTarefaCommand request, CancellationToken cancellationToken)
    {
        var estudanteId = _currentUser.EstudanteId ?? throw new InvalidOperationException("Estudante não identificado.");

        var conteudo = await _conteudos.ObterPorIdAsync(request.ConteudoId, cancellationToken)
                       ?? throw new InvalidOperationException("Conteúdo não encontrado.");

        if (conteudo.Tipo != TipoConteudo.Tarefa)
            throw new InvalidOperationException("Somente conteúdos do tipo tarefa podem ser entregues por esta rota.");

        var disciplina = await _disciplinas.ObterPorIdAsync(conteudo.DisciplinaEadId, cancellationToken)
                         ?? throw new InvalidOperationException("Disciplina não encontrada.");

        var curso = await _cursoEad.ObterPorIdAsync(disciplina.CursoEadId, cancellationToken)
                    ?? throw new InvalidOperationException("Curso EAD não encontrado.");

        var matriculas = await _academic.ListarMatriculasEadDoEstudanteAsync(estudanteId, cancellationToken);
        if (matriculas.All(m => m.CursoAcademicoId != curso.CursoId))
            throw new InvalidOperationException("Estudante não matriculado neste curso.");

        await _entregas.RegistrarEntregaAsync(new TarefaEntregaDto
        {
            EstudanteId = estudanteId,
            ConteudoId = conteudo.Id,
            CursoAcademicoId = curso.CursoId,
            Observacao = request.Observacao,
            UrlArquivo = request.UrlArquivo,
            EntregueEm = DateTime.UtcNow
        }, cancellationToken);

        return Unit.Value;
    }
}
