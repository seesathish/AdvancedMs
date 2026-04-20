using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using ResponseWrapperLib.Models.Responses.Products;
using AuthLibrary.Constants.Authentication;
using MudBlazor;
using InventoryApp.Extensions;

namespace InventoryApp.Pages.Products
{
    public partial class ProductList
    {
        [CascadingParameter]
        protected Task<AuthenticationState> AuthState { get; set; } = default!;
        [Inject]
        protected IAuthorizationService AuthService { get; set; } = default!;

        private List<ProductResponse> _products = [];
        private ProductResponse _product = new();

        private bool _canCreateProducts;
        private bool _canUpdateProducts;
        private bool _canDeleteProducts;
        private bool _canReadProducts;
        private bool _loaded;

        protected override async Task OnInitializedAsync()
        {
            var user = (await AuthState).User;
            _canCreateProducts = await AuthService.HasPermissionAsync(user, AppService.Product, AppFeature.Products, AppAction.Create);
            _canUpdateProducts = await AuthService.HasPermissionAsync(user, AppService.Product, AppFeature.Products, AppAction.Update);
            _canDeleteProducts = await AuthService.HasPermissionAsync(user, AppService.Product, AppFeature.Products, AppAction.Delete);
            _canReadProducts = await AuthService.HasPermissionAsync(user, AppService.Product, AppFeature.Products, AppAction.Read);

            await GetProductsAsync();

            _loaded = true;
        }

        private async Task GetProductsAsync()
        {
            var response = await _productService.GetAllAsync();
            if (response.IsSuccessful)
            {
                _products = response.Data;
            }
            else
            {
                foreach (var message in response.Messages)
                {
                    _snackBar.Add(message, Severity.Error);
                }
            }
        }

        private void Cancel()
        {
            _navigationManager.NavigateTo("/");
        }
    }
}
