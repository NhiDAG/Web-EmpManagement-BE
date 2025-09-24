using AutoMapper;
using EmployeeManagement.Model.DTO;
using EmployeeManagement.Queries.Request;
using EmployeeManagement.Repositories;
using MediatR;

namespace EmployeeManagement.Queries.Handlers
{
    public class GetMessageByKeywordQueryHandler : IRequestHandler<GetMessageByKeywordQuery,List<ChatMessageDTO>>
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IMapper _mapper;
        public GetMessageByKeywordQueryHandler(IMessageRepository messageRepository, IMapper mapper)
        {
            _messageRepository = messageRepository;
            _mapper = mapper;
        }

        public async Task<List<ChatMessageDTO>> Handle(GetMessageByKeywordQuery request, CancellationToken cancellationToken)
        {
            var message = await _messageRepository.GetMessagesByKeywordAsync(request.Keyword);
            if (message == null)
            {
                throw new KeyNotFoundException($"Message was not found.");
            }
            var result = _mapper.Map<List<ChatMessageDTO>>(message);
            return result;
        }
    }
}

