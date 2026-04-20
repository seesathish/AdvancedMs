using FluentValidation;
using ResponseWrapperLib.Models.Requests.Products;

namespace Application.Features.Brands.Validators
{
    public class CreateBrandRequestValidator : AbstractValidator<CreateBrandRequest>
    {
        public CreateBrandRequestValidator()
        {
            RuleFor(request => request.Name)
                .NotEmpty()
                .MaximumLength(60);
            RuleFor(request => request.Description)
                .MaximumLength(450);
        }
    }
}
