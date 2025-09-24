
using StackExchange.Redis;
using System.Text.Json;

namespace EmployeeManagement.Services.Caching
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _cache;
        private readonly string? _streamKey;

        public RedisCacheService(IConnectionMultiplexer connectionMultiplexer, IConfiguration configuration)
        {
            _cache = connectionMultiplexer.GetDatabase();
            _streamKey = configuration["Redis:StreamKey"];
        }

        public T? GetData<T>(string? key)
        {
            var data = _cache.StringGet(key);
            if (data.IsNullOrEmpty)
            {
                return default;
            }
            return JsonSerializer.Deserialize<T>(data);
        }

        public bool SetData<T>(string key, T data)
        {
            var serializedData = JsonSerializer.Serialize(data);
            return _cache.StringSet(key, serializedData);
        }

        public object RemoveData(string key)
        {
            var keyExists = _cache.KeyExists(key);
            if (keyExists)
            {
                return _cache.KeyDelete(key);
            }
            return false;
        }
    }
}