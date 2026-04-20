using FluentValidation;
using ResponseWrapperLib.Models.Requests.Identity;

namespace Application.Features.Users.Validators
{
    public class UserRegistrationRequestValidator : AbstractValidator<UserRegistrationRequest>
    {
        public UserRegistrationRequestValidator()
        {
            RuleFor(u => u.FirstName)
                .NotEmpty();
            RuleFor(u => u.Email)
                .EmailAddress();
        }
    }
}
