using EmployeeManagement.Model.Entity;
using MediatR;

namespace EmployeeManagement.Commands.Request
{
    public record DeleteMessageCommand : IRequest<ChatMessage>
    {
        public string MessageId { get; }
        public DeleteMessageCommand(string id)
        {
            MessageId = id;
        }
    }
}
