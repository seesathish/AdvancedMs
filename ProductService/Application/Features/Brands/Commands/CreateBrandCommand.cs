using Application.Pipelines;
using Domain;
using MediatR;
using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Brands.Commands
{
    public class CreateBrandCommand : IRequest<IResponseWrapper>, IValidateMe
    {
        public CreateBrandRequest CreateBrand { get; set; }
    }

    public class CreateBrandCommandHandler : IRequestHandler<CreateBrandCommand, IResponseWrapper>
    {
        private readonly IBrandService _brandService;

        public CreateBrandCommandHandler(IBrandService brandService)
        {
            _brandService = brandService;
        }

        public async Task<IResponseWrapper> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
        {
            var brand = new Brand { Name = request.CreateBrand.Name, Description = request.CreateBrand.Description };
            var newBrandId = await _brandService.CreateAsync(brand);
            return await ResponseWrapper<int>.SuccessAsync(data: newBrandId, message: "Brand created successfully.");
        }
    }
}
