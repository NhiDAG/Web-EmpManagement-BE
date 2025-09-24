using AutoMapper;
using EmployeeManagement.Commands.Request;
using EmployeeManagement.Configuration;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;


namespace EmployeeManagement.Commands.Handlers
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Employee>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<RealTimeHub> _hubContext;
        private readonly IValidator<CreateEmployeeCommand> _validator;

        public CreateEmployeeCommandHandler(IEmployeeRepository employeeRepository, IMapper mapper, IHubContext<RealTimeHub> hubContext, IValidator<CreateEmployeeCommand> validator)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _hubContext = hubContext;
            _validator = validator;
        }

        public async Task<Employee> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                throw new ValidationException(string.Join("; ", errors));
            }

            var employee = _mapper.Map<Employee>(request);
            if (await _employeeRepository.IsPhoneExistsAsync(request.Phone))
            {
                throw new Exception("Phone number is already in use.");
            }

            employee.Email = await GenerateUniqueEmailAsync(request.Name);

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            employee.Password = hashedPassword;

            await _employeeRepository.CreateEmployeeAsync(employee);
            var createdemployee = await _employeeRepository.GetEmployeeByIdAsync(employee.Id);
            var employeeList = await _employeeRepository.GetAllEmployeeAsync(1, 5);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Employee {createdemployee.Name} has been created.", employeeList);
            return createdemployee;
        }

        private async Task<string> GenerateUniqueEmailAsync(string name)
        {
            string normalized = name.ToLower().Normalize(NormalizationForm.FormD);
            string noDiacritics = new string(normalized
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            string editedName = Regex.Replace(noDiacritics, " ", "");
            string baseEmail = $"{editedName}@company.com";
            string email = baseEmail;
            int count = 1;

            while (await _employeeRepository.IsEmailExistsAsync(email))
            {
                email = $"{editedName}{count}@company.com";
                count++;
            }

            return email;
        }

    }
}