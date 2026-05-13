using MediatR;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Admin.Queries.ListarCursosEadAdmin;

public sealed record CursoEadResumoAdminDto(int CursoEadId, int CursoAcademicoId, string Nome, bool Sequencial);

public sealed record ListarCursosEadAdminQuery : IRequest<IReadOnlyList<CursoEadResumoAdminDto>>;

public sealed class ListarCursosEadAdminQueryHandler : IRequestHandler<ListarCursosEadAdminQuery, IReadOnlyList<CursoEadResumoAdminDto>>
{
    private readonly ICursoEadRepository _cursos;

    public ListarCursosEadAdminQueryHandler(ICursoEadRepository cursos)
    {
        _cursos = cursos;
    }

    public async Task<IReadOnlyList<CursoEadResumoAdminDto>> Handle(ListarCursosEadAdminQuery request, CancellationToken cancellationToken)
    {
        var list = await _cursos.ListarTodosAsync(cancellationToken);
        return list.Select(c => new CursoEadResumoAdminDto(c.Id, c.CursoId, c.Nome, c.Sequencial)).ToList();
    }
}
