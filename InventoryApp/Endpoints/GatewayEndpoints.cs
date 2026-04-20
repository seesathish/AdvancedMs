namespace InventoryApp.Endpoints
{
    public class GatewayEndpoints
    {
        public string GatewayBaseUrl { get; set; }
        public UserEndpoints UserEndpoints { get; set; }
        public RoleEndpoints RoleEndpoints { get; set; }
        public TokenEndpoints TokenEndpoints { get; set; }
        public ProductEndpoints ProductEndpoints { get; set; }
        public BrandEndpoints BrandEndpoints { get; set; }
        public InventoryEndpoints InventoryEndpoints { get; set; }
        public NotificationEndpoints NotificationEndpoints { get; set; }
    }

    public class UserEndpoints
    {
        public string Register { get; set; }
        public string GetById { get; set; }
        public string GetAll { get; set; }
        public string Update { get; set; }
        public string ChangePassword { get; set; }
        public string ChangeStatus { get; set; }
        public string GetRoles { get; set; }
        public string UpdateRoles { get; set; }

    }

    public class RoleEndpoints
    {
        public string Create { get; set; }
        public string Update { get; set; }
        public string Delete { get; set; }
        public string GetById { get; set; }
        public string GetAll { get; set; }
        public string GetPermissions { get; set; }
        public string UpdatePermissions { get; set; }
    }

    public class TokenEndpoints
    {
        public string GetToken { get; set; }
        public string GetRefreshToken { get; set; }
    }

    public class ProductEndpoints
    {
        public string Create { get; set; }
        public string Update { get; set; }
        public string Delete { get; set; }
        public string GetById { get; set; }
        public string GetAll { get; set; }
    }

    public class BrandEndpoints
    {
        public string Create { get; set; }
        public string Update { get; set; }
    }

    public class InventoryEndpoints
    {
        public string ChangeStatus { get; set; }
        public string Delete { get; set; }
        public string GetById { get; set; }
        public string GetByProductId { get; set; }
        public string GetAll { get; set; }
    }

    public class NotificationEndpoints
    {
        public string GetAll { get; set; }
    }
}
