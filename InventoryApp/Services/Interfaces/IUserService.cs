using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Interfaces
{
    public interface IUserService : IScoped
    {
        Task<IResponseWrapper<List<UserResponse>>> GetAllAsync();
        Task<IResponseWrapper<UserResponse>> GetByIdAsync(string userId);
        Task<IResponseWrapper<List<UserRoleViewModel>>> GetRolesAsync(string userId);
        Task<IResponseWrapper> RegisterUserAsync(UserRegistrationRequest request);
        Task<IResponseWrapper<string>> UpdateUserAsync(UpdateUserRequest request);
        Task<IResponseWrapper> ChangeUserStatusAsync(ChangeUserStatusRequest request);
        Task<IResponseWrapper> UpdateRolesAsync(UpdateUserRolesRequest request);
        Task<IResponseWrapper> ChangePasswordAsync(ChangePasswordRequest model);
    }
}
