using EmployeeManagement.Model.DTO;
using EmployeeManagement.Model.Entity;
using MediatR;

namespace EmployeeManagement.Commands.Request
{
    public record EditMessageCommand : IRequest<ChatMessage> 
    {
        public string MessageId { get; set; }
        public ChatMessageDTO MessageDTO { get; set; }
        public EditMessageCommand(string id, ChatMessageDTO messageDto) 
        { 
            MessageId = id;
            MessageDTO = messageDto;
        }
    }
}
