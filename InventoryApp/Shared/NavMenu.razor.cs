using AuthLibrary.Constants.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using InventoryApp.Extensions;

namespace InventoryApp.Shared
{
    public partial class NavMenu
    {
        [CascadingParameter]
        protected Task<AuthenticationState> AuthState { get; set; } = default!;
        [Inject]
        protected IAuthorizationService AuthService { get; set; } = default!;
        private bool _canViewUsers;
        private bool _canViewRoles;
        private bool _canViewProducts;

        protected override async Task OnInitializedAsync()
        {
            var user = (await AuthState).User;
            _canViewUsers = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.Users, AppAction.Read);
            _canViewRoles = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.UserRoles, AppAction.Read);
            _canViewProducts = await AuthService.HasPermissionAsync(user, AppService.Product, AppFeature.Products, AppAction.Read);
        }
    }
}
