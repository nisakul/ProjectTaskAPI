
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace ProjectTaskAPI.Helpers
{
    public class RedisCacheHelper
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<RedisCacheHelper> _logger;

        public RedisCacheHelper(
            IDistributedCache cache,
            ILogger<RedisCacheHelper> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<string?> GetAsync(string key)
        {
            try
            {
                return await _cache.GetStringAsync(key);
            }
            catch (RedisException ex)
            {
                _logger.LogWarning(ex, "Redis okuma hatası.");
                return null;
            }
        }

        public async Task SetAsync(string key, string value)
        {
            try
            {
                await _cache.SetStringAsync(key, value,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow =
                            TimeSpan.FromMinutes(5)
                    });
            }
            catch (RedisException ex)
            {
                _logger.LogWarning(ex, "Redis yazma hatası.");
            }
        }
    }
}
