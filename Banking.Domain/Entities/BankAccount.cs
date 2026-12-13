using Banking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using System.Xml;

namespace Banking.Domain.Entities
{
    public class BankAccount
    {
        public Guid Id { get; private set; }
        public string AccountNumber { get; private set; }
        public string AccountHolderName { get; private set; }
        public decimal Balance { get; private set; }
        public string Currency { get; private set; }
        public AccountStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        //  Rich Domain Model
        public BankAccount(string accountNumber, string accountHolderName, string currency) 
        {
            if(string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Account number cannot be null or whitespace.", nameof(accountNumber));
            }
            if(string.IsNullOrWhiteSpace(accountHolderName))
            {
                throw new ArgumentException("Account holder name cannot be null or whitespace.", nameof(accountHolderName));
            }
            if(string.IsNullOrWhiteSpace(currency))
            {
                throw new ArgumentException("Currency cannot be null or whitespace.", nameof(currency));
            }
            Id = new Guid();
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            Balance = 0;
            Currency = currency;
            Status = AccountStatus.Active;
            CreatedAt = DateTimeOffset.UtcNow;
        }
    }
}
