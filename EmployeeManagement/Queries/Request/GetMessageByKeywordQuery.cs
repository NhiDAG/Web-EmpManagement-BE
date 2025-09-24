using EmployeeManagement.Model.DTO;
using MediatR;

namespace EmployeeManagement.Queries.Request
{
    public class GetMessageByKeywordQuery : IRequest<List<ChatMessageDTO>>
    {
        public string Keyword { get; set; }

        public GetMessageByKeywordQuery(string keyword)
        {
            Keyword = keyword;
        }
    }
}
