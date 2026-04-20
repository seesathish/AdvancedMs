using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Products.Queries
{
    public class GetProductByIdQuery : IRequest<IResponseWrapper>
    {
        public int ProductId { get; set; }
    }

    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, IResponseWrapper>
    {
        private readonly IProductService _productService;

        public GetProductByIdQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IResponseWrapper> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var productInDb = await _productService.GetByIdAsync(request.ProductId);
            if (productInDb.Id is not 0)
            {
                return await ResponseWrapper<ProductResponse>.SuccessAsync(productInDb.Adapt<ProductResponse>());
            }
            return await ResponseWrapper.FailAsync(message: "Product does not exist.");
        }
    }
}
