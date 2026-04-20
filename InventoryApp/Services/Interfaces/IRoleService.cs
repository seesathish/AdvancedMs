using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Interfaces
{
    public interface IRoleService : IScoped
    {
        Task<IResponseWrapper<List<RoleResponse>>> GetRolesAsync();
        Task<IResponseWrapper<string>> CreateAsync(CreateRoleRequest request);
        Task<IResponseWrapper<string>> UpdateAsync(UpdateRoleRequest request);
        Task<IResponseWrapper<string>> DeleteAsync(string roleId);
        Task<IResponseWrapper<RoleClaimResponse>> GetPermissionsAsync(string roleId);
        Task<IResponseWrapper<string>> UpdatePermissionsAsync(UpdateRoleClaimsRequest request);
    }
}
