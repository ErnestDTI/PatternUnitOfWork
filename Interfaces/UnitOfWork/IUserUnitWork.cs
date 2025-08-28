using UnitOfWork.Interfaces.Repositories;

namespace UnitOfWork.Interfaces.UnitOfWork;

public interface IUserUnitWork : IDisposable
{
    IUserRepositorie UserRepositorie { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<bool> CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}