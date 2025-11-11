using System;
using System.Threading.Tasks;
using ServerApp.Model;

namespace ServerApp.Services
{
    public interface ICacheService
    {
        Task<Product[]> GetOrSetProductsAsync(string key, Func<Task<Product[]>> factory, TimeSpan? slidingExpiration = null);
    }
}
