using BuildingBlocks.CQRS;
using CatalogAPI.Models;
using Marten;
using MediatR;

namespace CatalogAPI.Products.DeleteProduct
{

    public record DeleteProductCommand(Guid Id) : ICommand<DeletProductResult>;
    public record DeletProductResult(bool IsSuccess);
    public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
    {
        public DeleteProductCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Product ID is required");
        }
    }
    public class DeleteProductCommandHandler(IDocumentSession documentSession) : ICommandHandler<DeleteProductCommand, DeletProductResult>
    {
        public async Task<DeletProductResult> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
        {
            //logger.LogInformation("DeleteProductHandler.Handle called with {@command}", command);
            documentSession.Delete<Product>(command.Id);
            await documentSession.SaveChangesAsync();
            return new DeletProductResult(true);
        }
    }
}
