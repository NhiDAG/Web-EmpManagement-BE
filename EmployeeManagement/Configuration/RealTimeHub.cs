using EmployeeManagement.Model.DTO;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services.ChatBot;
using Microsoft.AspNetCore.SignalR;

namespace EmployeeManagement.Configuration
{
    public class RealTimeHub : Hub 
    {
        private readonly IEmployeeRepository _repository;
        private readonly IGeminiService _geminiService;
        public RealTimeHub(IEmployeeRepository repository, IGeminiService geminiService)
        {
            _repository = repository;
            _geminiService = geminiService;
        }

        public async Task NotifyClients(string message, IEnumerable<EmployeeDTO> employees)
        {
            await Clients.All.SendAsync("ReceiveNotification", message, employees);
        }

        public override async Task OnConnectedAsync()
        {
            var employees = await _repository.GetAllEmployeeAsync(1, 5);

            await Clients.Caller.SendAsync("ReceiveNotification", "Get all employee successfully.", employees);

            await base.OnConnectedAsync();
        }

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            Console.WriteLine($"Client joined {groupName}");
        }
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            Console.WriteLine($"Client left {groupName}");
        }

        public async Task SendMessageToGroup(string groupName, string message)
        {
            await Clients.Group(groupName).SendAsync("ReceiveMessage", message);
        }

        //chat real-time
        public async Task SendMessage(string senderId, string receiverId, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", senderId, receiverId, message);
        }
    }
}