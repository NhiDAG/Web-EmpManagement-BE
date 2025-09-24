using EmployeeManagement.Model.DTO;
using MediatR;

namespace EmployeeManagement.Queries.Request
{
    public class GetEmployeeByIdQuery : IRequest<EmployeeDTO>
    {
        public string Id { get; set; }
        public GetEmployeeByIdQuery(string id)
        {
            Id = id;
        }
    }
}
