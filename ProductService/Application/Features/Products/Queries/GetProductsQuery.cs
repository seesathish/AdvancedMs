using Application.Pipelines;
using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Products.Queries
{
    public class GetProductsQuery : IRequest<ResponseWrapper<List<ProductResponse>>>, ICacheable
    {
        public string CacheKey { get; set; }
        public bool BypassCache { get; set; }
        public TimeSpan? SlidingExpiration { get; set; }

        public GetProductsQuery()
        {
            CacheKey = "GetProducts";
        }
    }

    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, ResponseWrapper<List<ProductResponse>>>
    {
        private readonly IProductService _productService;

        public GetProductsQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<ResponseWrapper<List<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var productsInDb = await _productService.GetAllAsync();
            if (productsInDb.Count > 0)
            {
                return await ResponseWrapper<List<ProductResponse>>
                    .SuccessAsync(data: productsInDb.Adapt<List<ProductResponse>>());
            }
            return await ResponseWrapper<List<ProductResponse>>.FailAsync(message: "No Products were found.");
        }
    }
}
