using THEONEEAD.Application.Contracts.Repositories;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AcademicMySqlDbContext _db;

    public UnitOfWork(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public Task<int> SalvarAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
