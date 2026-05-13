using MediatR;
using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Application.Features.Admin.Queries.ListarUsuariosEad;

public sealed record UsuarioEadListagemDto(
    int Id,
    string Login,
    byte Perfil,
    string PerfilNome,
    bool Ativo,
    DateTime? UltimoAcessoUtc);

public sealed record ListarUsuariosEadResult(IReadOnlyList<UsuarioEadListagemDto> Itens, int Total);

public sealed record ListarUsuariosEadQuery(string? Busca, int Pagina, int TamanhoPagina) : IRequest<ListarUsuariosEadResult>;

public sealed class ListarUsuariosEadQueryHandler : IRequestHandler<ListarUsuariosEadQuery, ListarUsuariosEadResult>
{
    private readonly IUsuarioEadAdminRepository _repo;

    public ListarUsuariosEadQueryHandler(IUsuarioEadAdminRepository repo)
    {
        _repo = repo;
    }

    public async Task<ListarUsuariosEadResult> Handle(ListarUsuariosEadQuery request, CancellationToken cancellationToken)
    {
        var (itens, total) = await _repo.ListarAsync(request.Busca, request.Pagina, request.TamanhoPagina, cancellationToken);
        return new ListarUsuariosEadResult(itens, total);
    }
}
