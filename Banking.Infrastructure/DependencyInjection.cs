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
            // Register your infrastructure services here
            return services;
        }
    }
}
