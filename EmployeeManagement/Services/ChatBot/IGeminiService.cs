namespace EmployeeManagement.Services.ChatBot
{
    public interface IGeminiService
    {
        Task<string> GetGeminiResponse(string message);
    }
}
