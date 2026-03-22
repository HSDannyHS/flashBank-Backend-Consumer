
using FlashBank.Application.Interfaces;
using Newtonsoft.Json;
using StackExchange.Redis;


namespace FlashBank.Infrastructure.Redis
{
    public class CacheService : ICacheService
    {
        private readonly IDatabase _db;

        public CacheService(IConnectionMultiplexer connection)
        {
            _db = connection.GetDatabase();

            // Verificar conexión
            if (!connection.IsConnected)
            {
                throw new Exception("No se pudo conectar a Redis.");
            }

        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var json = JsonConvert.SerializeObject(value);
            await _db.StringSetAsync(key, json, expiry: expiration, when: When.Always);
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var redisValue = await _db.StringGetAsync(key);
            if (redisValue.IsNullOrEmpty) return default;

            return JsonConvert.DeserializeObject<T>(redisValue.ToString());
        }
    }
}
