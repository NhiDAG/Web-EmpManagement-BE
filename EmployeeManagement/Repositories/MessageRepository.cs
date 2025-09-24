using EmployeeManagement.Connection;
using EmployeeManagement.Model.Entity;
using MongoDB.Driver;

namespace EmployeeManagement.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly IMongoCollection<ChatMessage> _message;

        public MessageRepository(MongoDBContext database)
        {
            _message = database.Database.GetCollection<ChatMessage>("message");
            var keys = Builders<ChatMessage>.IndexKeys.Text(x => x.Content);
            var model = new CreateIndexModel<ChatMessage>(keys);
            _message.Indexes.CreateOne(model);
        }

        public async Task InsertMessageAsync(ChatMessage message)
            => await _message.InsertOneAsync(message);

        public async Task EditMessageAsync(ChatMessage message)
            => await _message.ReplaceOneAsync(x => x.MessageId == message.MessageId, message);

        public async Task DeleteMessageAsync(string id)
            => await _message.DeleteOneAsync(x => x.MessageId == id);

        public async Task<ChatMessage> GetMessageByIdAsync(string id)
            => await _message.Find(x => x.MessageId == id).FirstOrDefaultAsync();

        public async Task<List<ChatMessage>> GetMessagesByKeywordAsync(string keyword)
            => await _message.Find(Builders<ChatMessage>.Filter.Text(keyword)).ToListAsync();

    }
}
