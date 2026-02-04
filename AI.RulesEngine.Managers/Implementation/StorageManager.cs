using AI.RulesEngine.Entities.Entities;
using AI.RulesEngine.Managers.Interfaces;
using AI.RulesEngine.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.RulesEngine.Managers.Implementation
{
    public class StorageManager : IStorageManager
    {
        private readonly IStorageRepository _storageRepository;
        private readonly IMemoryCache _cache;
        private const string ProductsCacheKey = "Products_Cache";
        private const string ProductRulesCacheKey = "ProductRules_Cache";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(15);

        public StorageManager(IStorageRepository storageRepository, IMemoryCache cache)
        {
            _storageRepository = storageRepository ?? throw new ArgumentNullException(nameof(storageRepository));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<List<ProductEntity>> GetProductsAsync()
        {
            // Try to get from cache first
            if (_cache.TryGetValue(ProductsCacheKey, out List<ProductEntity> cachedProducts))
            {
                return cachedProducts;
            }

            // Not in cache, fetch from repository
            var products = await _storageRepository.GetProductsAsync();

            // Store in cache with sliding expiration
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(_cacheExpiration)
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _cache.Set(ProductsCacheKey, products, cacheOptions);

            return products;
        }

        public async Task<List<ProductRulesEntity>> GetProductRulesAsync()
        {
            // Try to get from cache first
            if (_cache.TryGetValue(ProductRulesCacheKey, out List<ProductRulesEntity> cachedRules))
            {
                return cachedRules;
            }

            // Not in cache, fetch from repository
            var productRules = await _storageRepository.GetProductRulesAsync();

            // Store in cache with sliding expiration
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(_cacheExpiration)
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _cache.Set(ProductRulesCacheKey, productRules, cacheOptions);

            return productRules;
        }
    }
}
