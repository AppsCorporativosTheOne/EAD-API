using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Auth;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Admin.Queries.ListarUsuariosEad;
namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class UsuarioEadAdminRepository : IUsuarioEadAdminRepository
{
    private readonly AcademicMySqlDbContext _db;

    public UsuarioEadAdminRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public async Task<(IReadOnlyList<UsuarioEadListagemDto> Itens, int Total)> ListarAsync(
        string? busca,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        var q = _db.UsuariosEad.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var term = busca.Trim();
            q = q.Where(u => u.Login.Contains(term));
        }

        var total = await q.CountAsync(cancellationToken);
        var rows = await q
            .OrderBy(u => u.Login)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        var itens = rows
            .Select(u => new UsuarioEadListagemDto(
                u.Id,
                u.Login,
                u.Perfil,
                EadAuthRoles.ParaNomeRole(u.Perfil),
                u.Status,
                u.UltimoAcessoUtc))
            .ToList();

        return (itens, total);
    }

    public Task<bool> ExisteOutroComLoginAsync(int idExcluir, string loginNormalizado, CancellationToken cancellationToken = default) =>
        _db.UsuariosEad.AsNoTracking().AnyAsync(
            u => u.Id != idExcluir && u.Login == loginNormalizado,
            cancellationToken);

    public async Task<(string Login, byte Perfil, bool Status)?> ObterLoginPerfilStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var row = await _db.UsuariosEad.AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new { u.Login, u.Perfil, u.Status })
            .FirstOrDefaultAsync(cancellationToken);
        return row is null ? null : (row.Login, row.Perfil, row.Status);
    }

    public async Task<bool> AtualizarLoginPerfilAsync(int id, string loginNormalizado, byte perfil, CancellationToken cancellationToken = default)
    {
        var u = await _db.UsuariosEad.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (u is null) return false;
        u.Login = loginNormalizado;
        u.Perfil = perfil;
        return true;
    }

    public async Task<bool> AlterarStatusAsync(int id, bool status, CancellationToken cancellationToken = default)
    {
        var u = await _db.UsuariosEad.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (u is null) return false;
        u.Status = status;
        return true;
    }
}
