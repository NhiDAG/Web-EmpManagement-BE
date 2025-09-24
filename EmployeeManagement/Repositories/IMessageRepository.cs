using EmployeeManagement.Model.Entity;

namespace EmployeeManagement.Repositories
{
    public interface IMessageRepository
    {
        Task InsertMessageAsync(ChatMessage message);
        Task EditMessageAsync(ChatMessage message);
        Task DeleteMessageAsync(string id);
        Task<ChatMessage> GetMessageByIdAsync(string id);
        Task<List<ChatMessage>> GetMessagesByKeywordAsync(string keyword);
    }
}
