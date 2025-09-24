using EmployeeManagement.Commands.Request;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Repositories;
using MediatR;

namespace EmployeeManagement.Commands.Handlers
{
    public class DeleteMessageCommandHandler : IRequestHandler<DeleteMessageCommand, ChatMessage>
    {
        private readonly IMessageRepository _messageRepository;
        public DeleteMessageCommandHandler(IMessageRepository messageRepository) 
        {
            _messageRepository = messageRepository;
        }
        
        public async Task<ChatMessage> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
        {
            var message = await _messageRepository.GetMessageByIdAsync(request.MessageId);

            if (message == null)
                throw new KeyNotFoundException($"Message {request.MessageId} not found.");

            await _messageRepository.DeleteMessageAsync(request.MessageId);
            return message;
        }
    }
}
