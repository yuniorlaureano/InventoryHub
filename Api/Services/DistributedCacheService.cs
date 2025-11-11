using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using ServerApp.Model;

namespace ServerApp.Services
{
    public class DistributedCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public DistributedCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<Product[]> GetOrSetProductsAsync(string key, Func<Task<Product[]>> factory, TimeSpan? slidingExpiration = null)
        {
            var cached = await _cache.GetStringAsync(key);
            if (!string.IsNullOrEmpty(cached))
            {
                var fromCache = JsonSerializer.Deserialize<Product[]>(cached, _jsonOptions);
                if (fromCache is not null) return fromCache;
            }

            var products = await factory();

            var options = new DistributedCacheEntryOptions();
            if (slidingExpiration.HasValue)
                options.SetSlidingExpiration(slidingExpiration.Value);
            else
                options.SetSlidingExpiration(TimeSpan.FromMinutes(5));

            var json = JsonSerializer.Serialize(products, _jsonOptions);
            await _cache.SetStringAsync(key, json, options);

            return products;
        }
    }
}
