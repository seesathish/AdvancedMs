using Infrastructure;
using Application;

namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddIdentitySettings();
            builder.Services.AddJwtAuthentication(builder.Services.GetTokenSettings(builder.Configuration));
            builder.Services.AddSwaggerDocumentation();

            var cacheSettings = builder.Services.GetCacheSettings(builder.Configuration);

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = cacheSettings.DistinationUrl;
            });

            //builder.Services.ConfigureRabbitMQService(builder.Services.GetRabbitMQSettings(builder.Configuration));

            builder.Services.ConfigureSeriviceBusService(builder.Services.GetServiceBusSettings(builder.Configuration));

            builder.Services.AddDatabase(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddApplicationPackages();

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
