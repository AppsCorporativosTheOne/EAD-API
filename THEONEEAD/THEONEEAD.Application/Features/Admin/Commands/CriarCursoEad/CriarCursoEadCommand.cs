using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Application.Features.Admin.Commands.CriarCursoEad;

public sealed record CriarCursoEadCommand(int CursoAcademicoId, string Nome, bool Sequencial) : IRequest<int>;

public sealed class CriarCursoEadCommandHandler : IRequestHandler<CriarCursoEadCommand, int>
{
    private readonly IAcademicReadRepository _academic;
    private readonly ICursoEadRepository _cursoEad;
    private readonly IUnitOfWork _uow;

    public CriarCursoEadCommandHandler(IAcademicReadRepository academic, ICursoEadRepository cursoEad, IUnitOfWork uow)
    {
        _academic = academic;
        _cursoEad = cursoEad;
        _uow = uow;
    }

    public async Task<int> Handle(CriarCursoEadCommand request, CancellationToken cancellationToken)
    {
        if (!await _academic.CursoAcademicoEhEadAsync(request.CursoAcademicoId, cancellationToken))
            throw new InvalidOperationException("Somente cursos com tipo_curso = 2 (EAD) podem ter configuração EAD.");

        var existente = await _cursoEad.ObterPorCursoAcademicoIdAsync(request.CursoAcademicoId, cancellationToken);
        if (existente is not null)
            throw new InvalidOperationException("Já existe configuração EAD para este curso acadêmico.");

        var curso = CursoEad.Criar(request.CursoAcademicoId, request.Nome, request.Sequencial);
        await _cursoEad.AdicionarAsync(curso, cancellationToken);
        await _uow.SalvarAsync(cancellationToken);

        return curso.Id;
    }
}
