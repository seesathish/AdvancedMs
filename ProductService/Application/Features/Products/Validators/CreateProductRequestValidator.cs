using Application.Features.Brands;
using FluentValidation;
using ResponseWrapperLib.Models.Requests.Products;

namespace Application.Features.Products.Validators
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator(IBrandService brandService)
        {
            RuleFor(request => request.BrandId)
                //.Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustAsync(async (id, ct) => await brandService.DoesExistAsync(id))
                    .WithMessage("Brand does not exist.");
            RuleFor(request => request.Name)
                .NotEmpty()
                .MaximumLength(60);
            RuleFor(request => request.ReOrderThreshHold)
                .NotEmpty();
            RuleFor(request => request.Quantity)
                .NotEmpty();
        }
    }
}
