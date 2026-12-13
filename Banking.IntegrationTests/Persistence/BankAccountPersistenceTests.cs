using Banking.Domain.Entities;
using Banking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.IntegrationTests.Persistence
{
    [TestFixture]
    [NonParallelizable]
    public class BankAccountPersistenceTests
    {
        private DbContextOptions<BankingDbContext> _options = null!;

        [OneTimeSetUp]
        public async Task InitialiseDatabase()
        {
            _options = new DbContextOptionsBuilder<BankingDbContext>()
                .UseSqlServer(
                    "Server=localhost;" +
                    "Database=DigitalBankingDb_IntegrationTests;" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;")
                .Options;

            await using var context = new BankingDbContext(_options);

            await context.Database.MigrateAsync();
        }

        [Test]
        public async Task SaveBankAccount_ShouldPersistAccount()
        {
            // Arrange
            await using var context = new BankingDbContext(_options);
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            var account = new BankAccount(
                "10000001",
                "Karl",
                "GBP");

            // Act
            context.BankAccounts.Add(account);
            await context.SaveChangesAsync();

            context.ChangeTracker.Clear();

            var savedAccount = await context.BankAccounts
                .SingleAsync(x => x.Id == account.Id);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(savedAccount.Id, Is.EqualTo(account.Id));
                Assert.That(savedAccount.AccountNumber, Is.EqualTo("10000001"));
                Assert.That(savedAccount.AccountHolderName, Is.EqualTo("Karl"));
                Assert.That(savedAccount.Balance, Is.EqualTo(0m));
                Assert.That(savedAccount.Currency, Is.EqualTo("GBP"));
                Assert.That(savedAccount.Status, Is.EqualTo(account.Status));
            });

            await transaction.RollbackAsync();
        }
        [Test]
        public async Task SaveDuplicateAccountNumber_ShouldThrowException()
        {
            // Arrange
            await using var context = new BankingDbContext(_options);
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            var firstAccount = new BankAccount(
                "10000002",
                "Karl",
                "GBP");

            var secondAccount = new BankAccount(
                "10000002",
                "John",
                "GBP");

            context.BankAccounts.Add(firstAccount);
            await context.SaveChangesAsync();

            // Act
            context.BankAccounts.Add(secondAccount);

            // Assert
            var exception = Assert.ThrowsAsync<DbUpdateException>(
                async () => await context.SaveChangesAsync());

            Assert.That(
                exception!.InnerException,
                Is.TypeOf<Microsoft.Data.SqlClient.SqlException>());

            var sqlException =
                (Microsoft.Data.SqlClient.SqlException)exception.InnerException!;

            Assert.That(sqlException.Number, Is.AnyOf(2601, 2627));

            await transaction.RollbackAsync();
        }
    }
}
