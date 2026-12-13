using Banking.Application.Interfaces.Persistence;
using Banking.Domain.Entities;
using Banking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankingDbContext _context;
        private IUnitOfWork _unitOfWork;
        public AccountRepository(BankingDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }
        public async Task<BankAccount> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _context.BankAccounts.FindAsync(id, cancellationToken);
            if (result == null)
            {
                throw new KeyNotFoundException($"Bank account with ID {id} not found.");
            }

            return result;
        }
        public async Task AddAsync(BankAccount account, CancellationToken cancellationToken = default)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account), "Bank account cannot be null.");
            }
            if (!await ExistsByAccountNumberAsync(account.AccountNumber, cancellationToken))
            {
                throw new InvalidOperationException($"Bank account with number {account.AccountNumber} already exists.");
           
            }

            _context.BankAccounts.Add(account);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistsByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentNullException(nameof(accountNumber), "Account number cannot be null or whitespace.");
            }
            var exists = await _context.BankAccounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken);
            return exists;
        }

        public async Task<BankAccount> GetByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentNullException(nameof(accountNumber), "Account number cannot be null or whitespace.");
            }

            var account = await _context.BankAccounts.FirstOrDefaultAsync(a => a.AccountNumber == accountNumber, cancellationToken);

            if (account == null)
            {
                throw new KeyNotFoundException($"Bank account with number {accountNumber} not found.");
            }

            return account;
        }
    }
}
