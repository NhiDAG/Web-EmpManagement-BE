namespace EmployeeManagement.Services.Caching
{
    public interface IRedisCacheService
    {
        T? GetData<T>(string key);
        bool SetData<T>(string key, T data);
        object RemoveData(string key);
    }
}
