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
            builder.Services.AddDatabase(builder.Configuration);

            builder.Services.AddIdentitySettings();
            builder.Services.AddJwtAuthentication(builder.Services.GetTokenSettings(builder.Configuration));
            builder.Services.AddSwaggerDocumentation();

            //builder.Services.ConfigureRabbitMQService(builder.Services.GetRabbitMQSettings(builder.Configuration));
            builder.Services.ConfigureSeriviceBusService(builder.Services.GetServiceBusSettings(builder.Configuration));
            builder.Services.AddApplicationServices();
            builder.Services.AddApplicationPackages();

            builder.Services.RegisterNamedHttpClient();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
