using DocumentAPI.Application.Exceptions;
using DocumentAPI.Application.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace DocumentAPI.Infrastructure.Persistence;

public class UnitOfWork(DocumentDbContext context) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;

    public async Task<int> SaveChangesAsync()
    {
        return await context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            throw new TransactionAlreadyInProgressException();
        }

        _transaction = await context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null) return;

        try
        {
            await _transaction.RollbackAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        context.Dispose();
        _transaction?.Dispose();
    }
}
