using THEONEEAD.Application.Features.Admin.Queries.ListarUsuariosEad;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface IUsuarioEadAdminRepository
{
    Task<(IReadOnlyList<UsuarioEadListagemDto> Itens, int Total)> ListarAsync(
        string? busca,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteOutroComLoginAsync(int idExcluir, string loginNormalizado, CancellationToken cancellationToken = default);

    Task<(string Login, byte Perfil, bool Status)?> ObterLoginPerfilStatusAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> AtualizarLoginPerfilAsync(int id, string loginNormalizado, byte perfil, CancellationToken cancellationToken = default);

    Task<bool> AlterarStatusAsync(int id, bool status, CancellationToken cancellationToken = default);
}
