using AuthLibrary.Constants.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace InventoryApp.Services.Auth
{
    public class MustHavePermissionAttribute : AuthorizeAttribute
    {
        public MustHavePermissionAttribute(string service, string feature, string action) =>
            Policy = AppPermission.NameFor(service, feature, action);
    }
}
