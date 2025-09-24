using EmployeeManagement.Model.DTO;
using EmployeeManagement.Model.Entity;
using MediatR;

namespace EmployeeManagement.Commands.Request
{
    public class UpdateEmployeeCommand : IRequest<Employee>
    {
        public string Id { get; set; }
        public EmployeeDTO EmployeeDTO { get; set; }

        public UpdateEmployeeCommand(string id, EmployeeDTO employeeDTO)
        {
            Id = id;
            EmployeeDTO = employeeDTO;
        }
    }
}
