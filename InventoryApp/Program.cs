using InventoryApp.Endpoints;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace InventoryApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            var gatewayEndpointsConfig = builder.Configuration.GetSection("GatewayEndpoints").Get<GatewayEndpoints>();
            builder.Services.AddSingleton(gatewayEndpointsConfig);

            builder.AddClientServices();

            await builder.Build().RunAsync();
        }
    }
}
