using Toolbelt.Blazor;

namespace InventoryApp.Services.Interfaces
{
    public interface IHttpInterceptorService : IScoped
    {
        Task InterceptBeforeHttpAsync(object sender, HttpClientInterceptorEventArgs e);

        void RegisterEvent();
    }
}
