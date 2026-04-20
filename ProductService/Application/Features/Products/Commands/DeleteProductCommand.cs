using Application.Common.Services;
using MediatR;
using ResponseWrapperLib.Models.Requests.Products.Events;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Products.Commands
{
    public class DeleteProductCommand : IRequest<IResponseWrapper>
    {
        public int ProductId { get; set; }
    }

    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, IResponseWrapper>
    {
        private readonly IProductService _productService;
        private readonly IEventPublisher _eventPublisher;

        public DeleteProductCommandHandler(IProductService productService, IEventPublisher eventPublisher)
        {
            _productService = productService;
            _eventPublisher = eventPublisher;
        }

        public async Task<IResponseWrapper> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var productId = await _productService.DeleteAsync(request.ProductId);
            if (productId == 0)
            {
                return await ResponseWrapper.FailAsync(message: $"Product with {request.ProductId} ID does not exist.");
            }

            // Publish
            await _eventPublisher.PublishAync(@event: new ProductDeletedEvent
            {
                Id = productId
            },cancellation: cancellationToken);

            return await ResponseWrapper.SuccessAsync(message: "Product deleted successfully.");
        }
    }
}
