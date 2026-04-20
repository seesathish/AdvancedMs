using ABCGateway.Middlewares;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;

namespace ABCGateway
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Configuration.AddJsonFile(path: "ocelot.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("ABC Client", builder =>
                {
                    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                });
            });

            builder.Services.AddOcelot();
            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddIdentitySettings();

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseCors("ABC Client");

            app.UseMiddleware<ErrorHandlingMiddleware>();

            await app.UseOcelot();            

            app.Run();
        }
    }
}
