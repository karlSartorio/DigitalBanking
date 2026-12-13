using Banking.Application.Interfaces.Persistence;
using Banking.Infrastructure.Persistence;
using Banking.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure
{
    public static class DependencyInjection
    {
        // Once you implement your database context and repositories in the upcoming tickets,
        // you can add the following registrations inside this method:
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,  IConfiguration configuration)
        {
            var connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string not found.");

            services.AddDbContext<BankingDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IAccountRepository, AccountRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
