using Infrastructure;
using Application;
using Microsoft.Extensions.FileProviders;

namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddDatabase(builder.Configuration);
            builder.Services.AddApplicationPackages();
            builder.Services.AddApplicationServices();
            //builder.Services.ConfigureRabbitMQService(builder.Services.GetRabbitMQSettings(builder.Configuration));
            builder.Services.ConfigureSeriviceBusService(builder.Services.GetServiceBusSettings(builder.Configuration));
            builder.Services.GetEmailSettings(builder.Configuration);

            builder.Services.AddIdentitySettings();
            builder.Services.AddJwtAuthentication(builder.Services.GetTokenSettings(builder.Configuration));
            builder.Services.AddSwaggerDocumentation();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"Templates")),
                RequestPath = new PathString("/Templates")
            });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
