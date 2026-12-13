using Banking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Application.Interfaces.Persistence
{
    // contract for the account repository
    public interface IAccountRepository
    {
        Task<BankAccount> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<BankAccount> GetByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default);
        Task<bool> ExistsByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default);
        Task AddAsync(BankAccount account, CancellationToken cancellationToken = default);
    }
}
