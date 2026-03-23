using FlashBank.Application.Interfaces;
using FlashBank.Application.UseCases;
using FlashBank.Application.UseCases.Account;
using FlashBank.Application.UseCases.Transaction;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application
{
    public static class Extensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IKafkaConsumer, ProcessTransacctionInitHandler>();
            //services.AddValidatorsFromAssemblies(
            //    AppDomain.CurrentDomain.GetAssemblies().Where(a => a.FullName.Contains("UsaProAcademy.Application")).ToArray()
            //);

            return services;
        }

    }
}
