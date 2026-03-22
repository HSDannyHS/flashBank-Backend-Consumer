using FlashBank.Application.Interfaces;
using FlashBank.Domain.Interfaces.Repository;
using FlashBank.Infrastructure.Context;
using FlashBank.Infrastructure.Kafka.Messaging;
using FlashBank.Infrastructure.Redis;
using FlashBank.Infrastructure.Repository;
using FlashBank.Infrastructure.ServicesBuild;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace FlashBank.Infrastructure
{
    public static class Extensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<ContextDatabase>(options => options.UseNpgsql(configuration["DB_CONNECTION_STRING"]));
            ConexionUrl.Initialize(configuration);
            services.AddScoped<IContextDatabase, ContextDatabase>();
            services.AddScoped<IAccountRepository, AccountRepository>();
           services.AddScoped<ICacheService, CacheService>();
            //services.AddScoped<IFileRepository, FileRepository>();
            //services.AddScoped<INewsRepository, NewsRepository>();
            //services.AddScoped<BasicAuthFilter>();

            services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.NombreSeccion));

            var opcionesKafka = configuration.GetSection(KafkaOptions.NombreSeccion).Get<KafkaOptions>() ?? new KafkaOptions();

            services.AddHostedService<KafkaConsumer>();
            return services;
        }

    }
}
