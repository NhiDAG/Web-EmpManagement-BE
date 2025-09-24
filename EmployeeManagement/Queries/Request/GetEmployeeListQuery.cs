using EmployeeManagement.Model.Entity;
using MediatR;

namespace EmployeeManagement.Queries.Request
{
    public record GetEmployeeListQuery(int pageNumber, int pageSize) : IRequest<IEnumerable<Employee>>;
}
