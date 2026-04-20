using Application.Common.Services;
using Application.Pipelines;
using Domain;
using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Models.Requests.Products.Events;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Products.Commands
{
    public class CreateProductCommand : IRequest<IResponseWrapper>, IValidateMe
    {
        public CreateProductRequest CreateProduct { get; set; }
    }

    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, IResponseWrapper>
    {
        private readonly IProductService _productService;
        private readonly IEventPublisher _eventPublisher;

        public CreateProductCommandHandler(IProductService productService, IEventPublisher eventPublisher)
        {
            _productService = productService;
            _eventPublisher = eventPublisher;
        }

        public async Task<IResponseWrapper> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var productId = await _productService.CreateAsync(request.CreateProduct.Adapt<Product>());

            //var productCreatedEvent = new ProductCreatedEvent
            //{
            //    Id = productId,
            //    Name = request.CreateProduct.Name,
            //    ReOrderThreshHold = request.CreateProduct.ReOrderThreshHold,
            //    Quantity = 10
            //};

            await _eventPublisher.PublishAync(@event: new ProductCreatedEvent
            {
                Id = productId,
                Name = request.CreateProduct.Name,
                ReOrderThreshHold = request.CreateProduct.ReOrderThreshHold,
                Quantity = request.CreateProduct.Quantity
            }, cancellationToken);

            return await ResponseWrapper<int>.SuccessAsync(data: productId, message: "Product created successfully.");
        }
    }
}
