using AutoMapper;
using EmployeeManagement.Commands.Request;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Repositories;
using MediatR;

namespace EmployeeManagement.Commands.Handlers
{
    public class EditMessageCommandHandler : IRequestHandler<EditMessageCommand, ChatMessage>
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IMapper _mapper;

        public EditMessageCommandHandler(IMessageRepository messageRepository, IMapper mapper)
        {
            _messageRepository = messageRepository;
            _mapper = mapper;
        }

        public async Task<ChatMessage> Handle(EditMessageCommand request, CancellationToken cancellationToken)
        {
            var existingMessage = await _messageRepository.GetMessageByIdAsync(request.MessageId);

            if (existingMessage == null)
            {
                throw new KeyNotFoundException($"Message {request.MessageId} is not existed.");
            }
            _mapper.Map(request.MessageDTO, existingMessage);
            await _messageRepository.EditMessageAsync(existingMessage);
            return existingMessage;
        }
    }
}
