using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Admin.Commands.CriarDisciplinaEad;

public sealed record CriarDisciplinaEadCommand(int CursoEadId, string Nome, int Ordem) : IRequest<int>;

public sealed class CriarDisciplinaEadCommandHandler : IRequestHandler<CriarDisciplinaEadCommand, int>
{
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IUnitOfWork _uow;

    public CriarDisciplinaEadCommandHandler(ICursoEadRepository cursoEad, IDisciplinaEadRepository disciplinas, IUnitOfWork uow)
    {
        _cursoEad = cursoEad;
        _disciplinas = disciplinas;
        _uow = uow;
    }

    public async Task<int> Handle(CriarDisciplinaEadCommand request, CancellationToken cancellationToken)
    {
        var curso = await _cursoEad.ObterPorIdAsync(request.CursoEadId, cancellationToken)
                    ?? throw new InvalidOperationException("Curso EAD não encontrado.");

        var disciplina = DisciplinaEad.Criar(curso.Id, request.Nome, request.Ordem);
        await _disciplinas.AdicionarAsync(disciplina, cancellationToken);
        await _uow.SalvarAsync(cancellationToken);

        return disciplina.Id;
    }
}
