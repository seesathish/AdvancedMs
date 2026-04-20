using FluentValidation;
using ResponseWrapperLib.Models.Requests.Products;

namespace Application.Features.Brands.Validators
{
    public class UpdateBrandRequestValidator : AbstractValidator<UpdateBrandRequest>
    {
        public UpdateBrandRequestValidator(IBrandService brandService)
        {
            RuleFor(request => request.Id)
                .NotEmpty()
                .MustAsync(async (id, ct) => await brandService.DoesExistAsync(id))
                    .WithMessage("Brand does not exist.");

            RuleFor(request => request.Name)
                .NotEmpty()
                .MaximumLength(60);
            RuleFor(request => request.Description)
                .MaximumLength(450);
        }
    }
}
