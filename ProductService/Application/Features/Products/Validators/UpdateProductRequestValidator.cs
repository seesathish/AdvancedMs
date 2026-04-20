using Application.Features.Brands;
using FluentValidation;
using ResponseWrapperLib.Models.Requests.Products;

namespace Application.Features.Products.Validators
{
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
    {
        public UpdateProductRequestValidator(IProductService productService, IBrandService brandService)
        {
            RuleFor(request => request.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()                
                .MustAsync(async (id, ct) => await productService.DoesExistAsync(id))
                    .WithMessage("Product does not exist.");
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
