using EmployeeManagement.Model.Entity;
using MediatR;

namespace EmployeeManagement.Commands.Request
{
    public class DeleteEmployeeCommand : IRequest<Employee>
    {
        public string Id { get; }
        public DeleteEmployeeCommand(string id)
        {
            Id = id;
        }
    }
}
