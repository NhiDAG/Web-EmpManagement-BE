using AutoMapper;
using EmployeeManagement.Commands.Request;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Repositories;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using ZstdSharp.Unsafe;

namespace EmployeeManagement.Commands.Handlers
{
    public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, ChatMessage>
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IMapper _mapper;
        //private readonly IHubContext _hubContext;

        public SendMessageCommandHandler(IMessageRepository messageRepository, IMapper mapper) 
        { 
            _messageRepository = messageRepository;
            _mapper = mapper;
            //_hubContext = hubContext;
        }

        public async Task<ChatMessage> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            var message =  _mapper.Map<ChatMessage>(request);
            await _messageRepository.InsertMessageAsync(message);
            //await _hubContext.Clients.All.SendAsync("ReceiveMessage", message.SenderId, message.ReceiverId, message.Content);
            return message;
        }
    }
}
