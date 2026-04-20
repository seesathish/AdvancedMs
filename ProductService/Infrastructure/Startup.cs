using Application;
using Application.Common.Services;
using Application.Features.Brands;
using Application.Features.Images;
using Application.Features.Products;
using Infrastructure.Contexts;
using Infrastructure.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ResponseWrapperLib.Models.Requests.Products.Events;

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

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            return services
                .AddScoped<IProductService, ProductService>()
                .AddScoped<IBrandService, BrandService>()
                .AddScoped<IImageService, ImageService>()
                .AddScoped<IEventPublisher, EventPublisher>();
        }

        public static void ConfigureRabbitMQService(this IServiceCollection services, RabbitMQSettings rabbitMQSettings)
        {
            services.AddMassTransit(config =>
            {
                config.UsingRabbitMq((context, mqConfig) =>
                {
                    mqConfig.Host(rabbitMQSettings.Host, "/", host =>
                    {
                        host.Username(rabbitMQSettings.Username);
                        host.Password(rabbitMQSettings.Password);
                    });
                });
            });
        }

        public static void ConfigureSeriviceBusService(this IServiceCollection services, ServiceBusSettings serviceBusSettings)
        {
            services.AddMassTransit(config =>
            {
                config.UsingAzureServiceBus((context, busConfig) =>
                {
                    busConfig.Host(serviceBusSettings.ConnectionString);

                    busConfig.Message<ProductCreatedEvent>(msg =>
                    {
                        msg.SetEntityName(serviceBusSettings.TopicName);
                    });

                    busConfig.Message<ProductDeletedEvent>(msg =>
                    {
                        msg.SetEntityName(serviceBusSettings.TopicName);
                    });
                });
            });
        }
    }
}
