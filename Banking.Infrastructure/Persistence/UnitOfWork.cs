using Banking.Application.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BankingDbContext _context;
        public UnitOfWork(BankingDbContext context)
        {
            _context = context;
        }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
