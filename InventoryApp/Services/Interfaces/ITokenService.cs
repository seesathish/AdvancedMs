using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Wrappers;
using System.Security.Claims;

namespace InventoryApp.Services.Interfaces
{
    public interface ITokenService : IScoped
    {
        Task<IResponseWrapper> Login(TokenRequest request);

        Task<IResponseWrapper> Logout();

        Task<string> RefreshToken();

        Task<string> TryRefreshToken();

        Task<string> TryForceRefreshToken();

        Task<ClaimsPrincipal> CurrentUser();
    }
}
