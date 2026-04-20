using Application.Pipelines;
using Domain;
using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Brands.Commands
{
    public class UpdateBrandCommand : IRequest<IResponseWrapper>, IValidateMe
    {
        public UpdateBrandRequest UpdateBrand { get; set; }
    }

    public class UpdateBrandCommandHandler : IRequestHandler<UpdateBrandCommand, IResponseWrapper>
    {
        private readonly IBrandService _brandService;

        public UpdateBrandCommandHandler(IBrandService brandService)
        {
            _brandService = brandService;
        }

        public async Task<IResponseWrapper> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = new Brand { Id = request.UpdateBrand.Id, Name = request.UpdateBrand.Name, Description = request.UpdateBrand.Description };
            var updatedBrand = await _brandService.UpdateAsync(brand);

            return await ResponseWrapper<BrandResponse>
                .SuccessAsync(data: updatedBrand.Adapt<BrandResponse>(), message: "Brand updated successfully.");
        }
    }
}
