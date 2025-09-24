using EmployeeManagement.Commands.Request;
using EmployeeManagement.Configuration;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Repositories;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace EmployeeManagement.Commands.Handlers
{
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, Employee>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHubContext<RealTimeHub> _hubContext;

        public DeleteEmployeeCommandHandler(IEmployeeRepository employeeRepository, IHubContext<RealTimeHub> hubContext)
        {
            _employeeRepository = employeeRepository;
            _hubContext = hubContext;
        }
        public async Task<Employee> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(request.Id);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {request.Id} not found.");

            await _employeeRepository.DeleteEmployeeAsync(request.Id);
            var employeeList = await _employeeRepository.GetAllEmployeeAsync(1, 5);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Employee with id {employee.Id} has been deleted", employeeList);
            return employee;
        }
    }
}
