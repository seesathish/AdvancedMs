using Application;
using Application.Features.InventoryItems;
using Application.Features.InventoryItems.Consumers;
using Infrastructure.Contexts;
using Infrastructure.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class Startup
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
        {
            return services
                .AddDbContext<ApplicationDbContext>(options => options
                .UseSqlServer(config.GetConnectionString("DefaultConnection"), builder =>
                {
                    builder.MigrationsHistoryTable("Migrations", "EFCore");
                }));
        }

        public static void ConfigureRabbitMQService(this IServiceCollection services, RabbitMQSettings rabbitMQSettings)
        {
            services.AddMassTransit(config =>
            {
                config.AddConsumer<ProductCreatedEventConsumer>();
                config.AddConsumer<ProductDeletedEventConsumer>();
                config.UsingRabbitMq((context, mqConfig) =>
                {
                    mqConfig.Host(rabbitMQSettings.Host, host =>
                    {
                        host.Username(rabbitMQSettings.Username);
                        host.Password(rabbitMQSettings.Password);
                    });

                    mqConfig.ReceiveEndpoint(rabbitMQSettings.ProductCreatedEventQueue, ep =>
                    {
                        ep.PrefetchCount = 10;
                        ep.UseMessageRetry(r => r.Interval(3, TimeSpan.FromMilliseconds(rabbitMQSettings.RetryInMilliseconds)));
                        ep.ConfigureConsumer<ProductCreatedEventConsumer>(context);
                    });

                    mqConfig.ReceiveEndpoint(rabbitMQSettings.ProductDeletedEventQueue, ep =>
                    {
                        ep.PrefetchCount = 10;
                        ep.UseMessageRetry(r => r.Interval(3, TimeSpan.FromMilliseconds(rabbitMQSettings.RetryInMilliseconds)));
                        ep.ConfigureConsumer<ProductDeletedEventConsumer>(context);
                    });
                });
            });
        }

        public static void ConfigureSeriviceBusService(this IServiceCollection services, ServiceBusSettings serviceBusSettings)
        {
            services.AddMassTransit(config =>
            {
                config.AddConsumer<ProductCreatedEventConsumer>();
                config.AddConsumer<ProductDeletedEventConsumer>();

                config.UsingAzureServiceBus((context, busConfig) =>
                {
                    busConfig.Host(serviceBusSettings.ConnectionString);

                    busConfig.SubscriptionEndpoint(serviceBusSettings.ProductCreatedEventSubscription, serviceBusSettings.TopicName,
                        ep =>
                        {
                            ep.ConfigureConsumer<ProductCreatedEventConsumer>(context);
                            ep.UseMessageRetry(r => r.Interval(3, TimeSpan.FromMilliseconds(serviceBusSettings.RetryInMilliseconds)));
                        });

                    busConfig.SubscriptionEndpoint(serviceBusSettings.ProductDeletedEventSubscription, serviceBusSettings.TopicName,
                        ep =>
                        {
                            ep.ConfigureConsumer<ProductDeletedEventConsumer>(context);
                            ep.UseMessageRetry(r => r.Interval(3, TimeSpan.FromMilliseconds(serviceBusSettings.RetryInMilliseconds)));
                        });
                });
            });
        }

        public static void AddApplicationServices(this IServiceCollection services)
        {
            services
                .AddScoped<IInventoryItemService, InventoryItemService>();
        }
    }
}
