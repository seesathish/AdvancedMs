using Blazored.LocalStorage;
using InventoryApp.Endpoints;
using InventoryApp.Services.Auth;
using InventoryApp.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using ResponseWrapperLib.Wrappers;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace InventoryApp.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public TokenService(HttpClient httpClient, ILocalStorageService localStorage, AuthenticationStateProvider authenticationStateProvider,
            GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authenticationStateProvider = authenticationStateProvider;
            _gatewayEndpoints = gatewayEndpoints;
        }

        public async Task<ClaimsPrincipal> CurrentUser()
        {
            var state = await _authenticationStateProvider.GetAuthenticationStateAsync();
            return state.User;
        }

        public async Task<IResponseWrapper> Login(TokenRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.TokenEndpoints.GetToken, request);
            var result = await response.ToResponse<TokenResponse>();
            if (result.IsSuccessful)
            {
                var token = result.Data.Token;
                var refreshToken = result.Data.RefreshToken;

                await _localStorage.SetItemAsync(StorageConstants.AuthToken, token);
                await _localStorage.SetItemAsync(StorageConstants.RefreshToken, refreshToken);

                ((ApplicationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(request.Username);
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                return await ResponseWrapper.SuccessAsync();
            }
            else
            {
                return await ResponseWrapper.FailAsync(result.Messages);
            }
        }

        public async Task<IResponseWrapper> Logout()
        {
            await _localStorage.RemoveItemAsync(StorageConstants.AuthToken);
            await _localStorage.RemoveItemAsync(StorageConstants.RefreshToken);

            ((ApplicationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
            return await ResponseWrapper.SuccessAsync();
        }

        public async Task<string> RefreshToken()
        {
            var token = await _localStorage.GetItemAsync<string>(StorageConstants.AuthToken);
            var refreshToken = await _localStorage.GetItemAsync<string>(StorageConstants.RefreshToken);

            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.TokenEndpoints.GetRefreshToken,
                new RefreshTokenRequest { Token = token, RefreshToken = refreshToken });

            var result = await response.ToResponse<TokenResponse>();

            if (!result.IsSuccessful)
            {
                throw new ApplicationException("Something went wrong during the refresh token action");
            }

            token = result.Data.Token;
            refreshToken = result.Data.RefreshToken;
            await _localStorage.SetItemAsync(StorageConstants.AuthToken, token);
            await _localStorage.SetItemAsync(StorageConstants.RefreshToken, refreshToken);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return token;
        }

        public async Task<string> TryForceRefreshToken()
        {
            //check if token exists
            var availableToken = await _localStorage.GetItemAsync<string>(StorageConstants.RefreshToken);
            if (string.IsNullOrEmpty(availableToken)) return string.Empty;
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var exp = user.FindFirst(c => c.Type.Equals("exp"))?.Value;
            var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp));
            var timeUTC = DateTime.UtcNow;
            var diff = expTime - timeUTC;

            //On your last 5 minute before token expires, we refresh your token.
            if (diff.TotalMinutes <= 5)
                return await RefreshToken();
            return string.Empty;
        }

        public async Task<string> TryRefreshToken()
        {
            return await RefreshToken();
        }
    }
}
