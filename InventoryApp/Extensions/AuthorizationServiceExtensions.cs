using AuthLibrary.Constants.Authentication;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace InventoryApp.Extensions
{
    public static class AuthorizationServiceExtensions
    {
        public static async Task<bool> HasPermissionAsync(this IAuthorizationService service, ClaimsPrincipal user, string serviceName, string feature, string action)
            => (await service.AuthorizeAsync(user, null, AppPermission.NameFor(serviceName, feature, action))).Succeeded;
    }
}
