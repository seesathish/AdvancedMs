using AuthLibrary.Constants.Authentication;
using InventoryApp.Pages.Identity.Dialogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using InventoryApp.Extensions;

namespace InventoryApp.Pages.Identity
{
    public partial class Roles
    {
        [CascadingParameter]
        protected Task<AuthenticationState> AuthState { get; set; } = default!;
        [Inject]
        protected IAuthorizationService AuthService { get; set; } = default!;

        private List<RoleResponse> _roleList = [];
        private RoleResponse _role = new();

        private bool _canCreateRoles;
        private bool _canUpdateRoles;
        private bool _canDeleteRoles;
        private bool _canViewRoleClaims;
        private bool _loaded;

        protected override async Task OnInitializedAsync()
        {
            var user = (await AuthState).User;
            _canCreateRoles = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.Roles, AppAction.Create);
            _canUpdateRoles = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.Roles, AppAction.Update);
            _canDeleteRoles = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.Roles, AppAction.Delete);
            _canViewRoleClaims = await AuthService.HasPermissionAsync(user, AppService.Identity, AppFeature.RoleClaims, AppAction.Read);

            await GetRolesAsync();
            _loaded = true;
        }

        private async Task GetRolesAsync()
        {
            var response = await _roleService.GetRolesAsync();
            if (response.IsSuccessful)
            {
                _roleList = response.Data.ToList();
            }
            else
            {
                foreach (var message in response.Messages)
                {
                    _snackBar.Add(message, Severity.Error);
                }
            }
        }

        private void ManagePermissions(string roleId)
        {
            _navigationManager.NavigateTo($"/pages/identity/role-permissions/{roleId}");
        }

        private async Task CreateRoleDialog()
        {
            var parameters = new DialogParameters();
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = true };
            var dialog = _dialogService.Show<CreateRole>("Create New Role", parameters, options);
            var result = await dialog.Result;

            if (!result.Canceled)
            {
                await GetRolesAsync();
            }
        }

        private async Task UpdateRoleDialog(string roleId)
        {
            var roleToUpdate = _roleList.First(role => role.Id == roleId);

            var parameters = new DialogParameters()
            {
                { nameof(UpdateRole.UpdateRoleRequest), new UpdateRoleRequest
                    {
                        RoleId = roleId,
                        Name = roleToUpdate.Name,
                        Description = roleToUpdate.Description,
                    }
                }
            };
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = true };
            var dialog = _dialogService.Show<UpdateRole>("Update Role", parameters, options);
            var result = await dialog.Result;

            if (!result.Canceled)
            {
                await GetRolesAsync();
            }
        }

        private async Task Delete(string roleId)
        {
            string deleteContent = "Are you sure you want to delete Role?";
            var parameters = new DialogParameters
            {
                {nameof(Shared.Components.Dialogs.DeleteConfirmation.ConfirmationMessage), string.Format(deleteContent, roleId)}
            };
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = true };
            var dialog = _dialogService.Show<Shared.Components.Dialogs.DeleteConfirmation>("Delete", parameters, options);
            var result = await dialog.Result;
            if (!result.Canceled)
            {
                var response = await _roleService.DeleteAsync(roleId);
                if (response.IsSuccessful)
                {
                    await GetRolesAsync();
                    _snackBar.Add(response.Messages[0], Severity.Success);
                }
                else
                {
                    foreach (var message in response.Messages)
                    {
                        _snackBar.Add(message, Severity.Error);
                    }
                }
            }
        }

        private void Cancel()
        {
            _navigationManager.NavigateTo("/");
        }
    }
}
