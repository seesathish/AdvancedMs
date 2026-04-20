using AuthLibrary.Constants.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using InventoryApp.Extensions;

namespace InventoryApp.Pages.Identity
{
    public partial class UserRoles
    {
        [CascadingParameter]
        protected Task<AuthenticationState> AuthState { get; set; } = default!;
        [Inject]
        protected IAuthorizationService AuthService { get; set; } = default!;
        [Parameter]
        public string UserId { get; set; } = string.Empty;


        private List<UserRoleViewModel> _userRolesList = [];
        private UserResponse _user = new();
        private UserRoleViewModel _userRole = new();
        private bool _canUpdateUserRoles;
        private bool _loaded;
        private string _title = string.Empty;
        private string _descr = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            var user = (await AuthState).User;
            _canUpdateUserRoles = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.UserRoles, AppAction.Update);

            await GetUserByIdsAsync(UserId);
            await GetRolesAsync(UserId);
            _loaded = true;
        }

        private async Task GetUserByIdsAsync(string userId)
        {
            var response = await _userService.GetByIdAsync(userId);
            if (response.IsSuccessful)
            {
                _user = response.Data;
                _title = $"{_user.FirstName} {_user.LastName}";
                _descr = $"Manage {_user.FirstName} {_user.LastName}'s roles.";
            }
        }

        private async Task GetRolesAsync(string userId)
        {
            var response = await _userService.GetRolesAsync(userId);
            if (response.IsSuccessful)
            {
                _userRolesList = response.Data;
            }
            else
            {
                foreach (var message in response.Messages)
                {
                    _snackBar.Add(message, Severity.Error);
                }
            }
        }

        private async Task UpdateUserRolesAsync()
        {
            var request = new UpdateUserRolesRequest()
            {
                UserId = UserId,
                Roles = _userRolesList
            };
            var result = await _userService.UpdateRolesAsync(request);
            if (result.IsSuccessful)
            {
                _snackBar.Add(result.Messages[0], Severity.Success);
                _navigationManager.NavigateTo("/pages/identity/users");
            }
            else
            {
                foreach (var error in result.Messages)
                {
                    _snackBar.Add(error, Severity.Error);
                }
            }
        }

        private void Cancel()
        {
            _navigationManager.NavigateTo("/pages/identity/users");
        }
    }
}
