using Banking.Domain.Entities;
using Banking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.UnitTests.Domain.Entities
{
    [TestFixture]
    public class BankAccountTest
    {
        [Test]
        public void BankAccountCreation_ShouldCreateAccount_WhenBusinessRulesAreMet()
        {
            // Arrange
            string accountNumber = "9999";
            string accountHolderName = "K";
            string currency = "Yen";
            // Act
            var bankAccount = new BankAccount(accountNumber, accountHolderName, currency);
            // Assert
            Assert.That(bankAccount, Is.Not.Null);
            Assert.That(accountNumber, Is.EqualTo(bankAccount.AccountNumber));
            Assert.That(accountHolderName, Is.EqualTo(bankAccount.AccountHolderName));
            Assert.That(currency, Is.EqualTo(bankAccount.Currency));
            Assert.That(0, Is.EqualTo(bankAccount.Balance));
            Assert.That(AccountStatus.Active, Is.EqualTo(bankAccount.Status));
        }
        [Test]
        public void BankAccountCreation_ShouldThrowArgumentException_WhenAccountHolderNameIsNullOrWhitespace()
        {
            // Arrange
            string accountNumber = "9999";
            string accountHolderName = " ";
            string currency = "Yen";
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new BankAccount(accountNumber, accountHolderName, currency));
            Assert.That(ex.ParamName, Is.EqualTo("accountHolderName"));
        }
        [Test]
        public void BankAccountCreation_ShouldThrowArgumentException_WhenAccountNumberIsNullOrWhitespace()
        {
            // Arrange
            string accountNumber = " ";
            string accountHolderName = "K";
            string currency = "Yen";
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new BankAccount(accountNumber, accountHolderName, currency));
            Assert.That(ex.ParamName, Is.EqualTo("accountNumber"));
        }
        [Test]
        public void BankAccountCreation_ShouldThrowArgumentException_WhenCurrencyIsNullOrWhitespace()
        {
            // Arrange
            string accountNumber = "9999";
            string accountHolderName = "K";
            string currency = " ";
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new BankAccount(accountNumber, accountHolderName, currency));
            Assert.That(ex.ParamName, Is.EqualTo("currency"));
        }
    }
}
