
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BasketAPI.Data
{
    public class CachedBasketRepository(IBasketRepository basketRepository, IDistributedCache cache) : IBasketRepository
    {
        public async Task<ShoppingCart> GetBasket(string userName, CancellationToken cancellationToken = default)
        {
            var cachedBasked = await cache.GetStringAsync(userName, cancellationToken);
            if (cachedBasked != null)
            {
                return JsonSerializer.Deserialize<ShoppingCart>(cachedBasked)!;
            }
            var basket = await basketRepository.GetBasket(userName,cancellationToken);
            await cache.SetStringAsync(userName, JsonSerializer.Serialize(basket), cancellationToken);
            return basket;
        }

        public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
        {
            await basketRepository.StoreBasket(basket,cancellationToken);
            await cache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(basket),cancellationToken);
            return basket;
        }

        public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
        {
            await basketRepository.DeleteBasket(userName, cancellationToken);
            await cache.RemoveAsync(userName,cancellationToken);
            return true;
        }
    }
}
