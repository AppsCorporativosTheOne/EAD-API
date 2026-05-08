namespace THEONEEAD.Application.Contracts.Repositories;

public interface IUnitOfWork
{
    Task<int> SalvarAsync(CancellationToken cancellationToken = default);
}
