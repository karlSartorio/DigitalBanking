using Banking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure.Persistence.Configuration
{
    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        // EF Core Fluent API configurations
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .HasMaxLength(8);

            builder.HasIndex(x => x.AccountNumber)
                .IsUnique();

            builder.Property(x => x.AccountHolderName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Balance)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(x => x.Currency)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(x => x.Status)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetimeoffset");

            builder.Property(x => x.CreatedAt)
                .IsRequired();
        }
    }
}
