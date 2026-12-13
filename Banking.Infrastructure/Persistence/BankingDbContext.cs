using Banking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure.Persistence
{
    public class BankingDbContext : DbContext
    {
        public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
        public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            // won't need to manually register every entity configuration as your project grows.
            modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BankingDbContext).Assembly);
        }
    }
}
