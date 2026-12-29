
using BasketAPI.Exceptions;

namespace BasketAPI.Data
{
    public class BasketRepository(IDocumentSession documentSession) : IBasketRepository
    {
        public Task<ShoppingCart> GetBasket(string userName, CancellationToken cancellationToken = default)
        {
            var basket = documentSession.LoadAsync<ShoppingCart>(userName, cancellationToken);
            return basket is null ? throw new BasketNotFoundException(userName) : basket;    
        }

        public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
        {
            documentSession.Store<ShoppingCart>(basket);
            await documentSession.SaveChangesAsync(cancellationToken);
            return basket;
        }

        public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
        {
            documentSession.Delete<ShoppingCart>(userName);
            await documentSession.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
