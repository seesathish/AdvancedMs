using ResponseWrapperLib.Models.Responses.Identity;

namespace ResponseWrapperLib.Models.Requests.Identity
{
    public class UpdateRoleClaimsRequest
    {
        public string RoleId { get; set; }
        public List<RoleClaimViewModel> RoleClaims { get; set; }
    }
}
