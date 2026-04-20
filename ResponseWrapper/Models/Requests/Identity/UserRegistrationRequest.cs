namespace ResponseWrapperLib.Models.Requests.Identity
{
    public class UserRegistrationRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ComfirmPassword { get; set; }
        public string PhoneNumber { get; set; }
        public bool AutoComfirmEmail { get; set; }
        public bool ActivateUser { get; set; }
    }
}
