using Microsoft.EntityFrameworkCore.Storage;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.DAL.Context;

namespace TransportionWebApi.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TransportionDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(TransportionDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(
                cancellationToken);
        }

        public async Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException(
                    "An active transaction already exists.");
            }

            _transaction = await _context.Database
                .BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException(
                    "No active transaction exists.");
            }

            await _transaction.CommitAsync(cancellationToken);

            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                return;
            }

            try
            {
                await _transaction.RollbackAsync(
                    cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;

                _context.ChangeTracker.Clear();
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }
}