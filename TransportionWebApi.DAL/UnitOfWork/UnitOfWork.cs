using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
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

        public Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            return BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);
        }

        public async Task BeginTransactionAsync(
            IsolationLevel isolationLevel,
            CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException(
                    "An active transaction already exists.");
            }

            _transaction =
                await _context.Database.BeginTransactionAsync(
                    isolationLevel,
                    cancellationToken);
        }

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException(
                    "No active transaction exists.");
            }

            await _transaction.CommitAsync(
                cancellationToken);

            var transaction = _transaction;

            _transaction = null;

            await transaction.DisposeAsync();
        }

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
                return;

            var transaction = _transaction;

            _transaction = null;

            try
            {
                await transaction.RollbackAsync(
                    cancellationToken);
            }
            finally
            {
                try
                {
                    await transaction.DisposeAsync();
                }
                finally
                {
                    _context.ChangeTracker.Clear();
                }
            }
        }

        public void Dispose()
        {
            var transaction = _transaction;

            _transaction = null;

            transaction?.Dispose();
        }
    }
}