using EmployeeManagement.Model.Entity;
using MediatR;

namespace EmployeeManagement.Commands.Request
{
    public record SendMessageCommand : IRequest<ChatMessage>
    {
        public string SenderId { get; set; } = default!;
        public string ReceiverId { get; set; } = default!;
        public string Content { get; set; } = default!;
    }
}
