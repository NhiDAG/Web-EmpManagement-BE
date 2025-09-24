using AutoMapper;
using EmployeeManagement.Model.DTO;
using EmployeeManagement.Queries.Request;
using EmployeeManagement.Repositories;
using MediatR;

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDTO>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<EmployeeDTO> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetEmployeeByIdAsync(request.Id);
        if (employee == null)
        {
            throw new KeyNotFoundException($"Employee with ID {request.Id} was not found.");
        }
        var result = _mapper.Map<EmployeeDTO>(employee);
        return result;
    }
}