using BuildingBlocks.CQRS;
using CatalogAPI.Models;
using Marten;

namespace CatalogAPI.Products.GetProducts
{

    //public record GetProductsQuery() : IQuery<GetProductsResult>;

    //public record GetProductsResult(IEnumerable<Product> Products);
    //public class GetProductsQueryHandler(IDocumentSession documentSession, ILogger<GetProductsQueryHandler> logger) : IQueryHandler<GetProductsQuery, GetProductsResult>
    //{
    //    public async Task<GetProductsResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    //    {
    //        logger.LogInformation("GetProductsQueryHandler.Handle called with {@Query}", query);

    //        var products = await documentSession.Query<Product>().ToListAsync(cancellationToken);

    //        return new GetProductsResult(products);
    //    }
    //}




    public record GetProductsQuery() : IQuery<GetProductsResult>;

    public record GetProductsResult(IEnumerable<Product> Products);

    public class GetProductsQueryHandler(IDocumentSession documentSession) : IQueryHandler<GetProductsQuery, GetProductsResult>
    {
        public async Task<GetProductsResult> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await documentSession.Query<Product>().ToListAsync(cancellationToken);

            return new GetProductsResult(products);
        }
    }
}
