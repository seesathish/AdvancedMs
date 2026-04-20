using Application.Pipelines;
using Domain;
using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Products.Commands
{
    public class UpdateProductCommand : IRequest<IResponseWrapper>, IValidateMe
    {
        public UpdateProductRequest UpdateProduct { get; set; }
    }

    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, IResponseWrapper>
    {
        private readonly IProductService _productService;

        public UpdateProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IResponseWrapper> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var updatedProduct = await _productService.UpdateAsync(request.UpdateProduct.Adapt<Product>());
            return await ResponseWrapper<ProductResponse>
                .SuccessAsync(data: updatedProduct.Adapt<ProductResponse>(), message: "Product updated successfully.");
        }
    }
}
