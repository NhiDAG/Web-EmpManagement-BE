using AutoMapper;
using EmployeeManagement.Model.Entity;
using EmployeeManagement.Queries.Request;
using EmployeeManagement.Repositories;
using MediatR;


namespace EmployeeManagement.Queries.Handlers
{
    public class GetEmployeeListQueryHandler : IRequestHandler<GetEmployeeListQuery, IEnumerable<Employee>>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public GetEmployeeListQueryHandler(IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Employee>> Handle(GetEmployeeListQuery request, CancellationToken cancellationToken)
        {
            var employees = await _employeeRepository.GetAllEmployeeAsync(request.pageNumber, request.pageSize);
            var result = _mapper.Map<IEnumerable<Employee>>(employees);
            return result;
        }
    }
}