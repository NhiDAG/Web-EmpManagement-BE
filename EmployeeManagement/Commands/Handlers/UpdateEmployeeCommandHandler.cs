using AutoMapper;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Repositories;
using Microsoft.AspNetCore.SignalR;
using MediatR;
using EmployeeManagement.Configuration;
using EmployeeManagement.Commands.Request;

namespace EmployeeManagement.Commands.Handlers
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Employee>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<RealTimeHub> _hubContext;


        public UpdateEmployeeCommandHandler(IEmployeeRepository employeeRepository, IMapper mapper, IHubContext<RealTimeHub> hubContext)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<Employee> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var existingEmployee = await _employeeRepository.GetEmployeeByIdAsync(request.Id);
            if (existingEmployee == null)
                throw new KeyNotFoundException($"Employee with ID {request.Id} not found.");

            _mapper.Map(request.EmployeeDTO, existingEmployee);

            await _employeeRepository.UpdateEmployeeAsync(existingEmployee);
            var employeeList = await _employeeRepository.GetAllEmployeeAsync(1, 5);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Employee named: {existingEmployee.Name} has been updated.", employeeList);
            return existingEmployee;
        }
    }
}
