using MongoDB.Driver;

namespace EmployeeManagement.Connection
{
    public class MongoDBContext
    {
        private readonly IConfiguration _configuration;
        public readonly IMongoDatabase _database;

        public MongoDBContext(IConfiguration configuration)
        {
            _configuration = configuration;
            var connection = _configuration.GetConnectionString("MongoConnection");
            var mongoClient = new MongoClient(connection);
            _database = mongoClient.GetDatabase("api_demo");
        }

        public IMongoDatabase Database => _database;
    }
}