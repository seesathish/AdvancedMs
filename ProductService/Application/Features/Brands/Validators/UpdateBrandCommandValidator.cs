using Application.Features.Brands.Commands;
using FluentValidation;

namespace Application.Features.Brands.Validators
{
    public class UpdateBrandCommandValidator : AbstractValidator<UpdateBrandCommand>
    {
        public UpdateBrandCommandValidator(IBrandService brandService)
        {
            RuleFor(command => command.UpdateBrand)
                .SetValidator(new UpdateBrandRequestValidator(brandService));
        }
    }
}
