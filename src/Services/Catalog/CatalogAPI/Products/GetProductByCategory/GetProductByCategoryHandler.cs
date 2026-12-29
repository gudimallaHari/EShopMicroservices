namespace CatalogAPI.Products.GetProductByCategory
{

    public record GetProductByCategoryQuery(string category) : IQuery<GetProductByCategoryResult>;

    public record GetProductByCategoryResult(IEnumerable<Product> Products);
    internal class GetProductByCategoryQueryHandler(IDocumentSession documentSession) : IQueryHandler<GetProductByCategoryQuery, GetProductByCategoryResult>
    {
        public async Task<GetProductByCategoryResult> Handle(GetProductByCategoryQuery query, CancellationToken cancellationToken)
        {
            //logger.LogInformation("GetProductByCategoryHandler.Handle called with {@Query}", query);
            var Products =await documentSession.Query<Product>().Where(x => x.Category.Contains(query.category)).ToListAsync(cancellationToken);
            return new GetProductByCategoryResult(Products);
        }
    }
}
