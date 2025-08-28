using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using UnitOfWork.Data.context;
using UnitOfWork.Interfaces.Repositories;
using UnitOfWork.Interfaces.UnitOfWork;

namespace UnitOfWork.Data.UnitOfWork;

public class UserUnitWork : IUserUnitWork
{
    private readonly Contextdb _context;
    private IDbContextTransaction? _transaction;
    public IUserRepositorie UserRepositorie { get; private set; }

    public UserUnitWork(Contextdb context, IUserRepositorie userRepositorie)
    {
        _context = context;
        UserRepositorie = userRepositorie;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> CommitAsync(CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
    }
}
