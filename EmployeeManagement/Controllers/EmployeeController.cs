using AutoMapper;
using EmployeeManagement.Commands.Request;
using EmployeeManagement.Model.DTO;
using EmployeeManagement.Queries.Request;
using EmployeeManagement.Services.Caching;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Model.Entity;
using Microsoft.AspNetCore.Authorization;
using FluentValidation;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController : ControllerBase
    {
        private readonly IRedisCacheService _cache;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public EmployeeController(IRedisCacheService cache, IMediator mediator, IMapper mapper)
        {
            _cache = cache;
            _mediator = mediator;
            _mapper = mapper;
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees(int page = 1, int pageSize = 5)
        {
            var query = new GetEmployeeListQuery(page, pageSize);
            var employees = await _mediator.Send(query);

            if (!employees.Any()) return Ok(new List<Employee>());

            return Ok(employees);
        }


        [Authorize(Policy = "AdminOnly")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(string id)
        {
            var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));
            if (employee == null)
                return NotFound();
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommand createEmployeeCommand)
        {
            try
            {
                var createdEmployee = await _mediator.Send(createEmployeeCommand);
                _cache.RemoveData("employees");
                return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmployee.Id }, new { email = createdEmployee.Email });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { errors = ex.Message.Split("; ") });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee([FromRoute] string id, [FromBody] EmployeeDTO employeeDTO)
        {
            if (employeeDTO == null)
                return BadRequest("Employee data is required.");

            var command = new UpdateEmployeeCommand(id, employeeDTO);
            var updatedEmployee = await _mediator.Send(command);

            if (updatedEmployee == null)
                return NotFound($"Employee with ID {id} not found.");

            _cache.RemoveData("employees");

            return Ok($"Employee with ID {id} updated successfully.");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] string id)
        {
            var command = new DeleteEmployeeCommand(id);

            var result = await _mediator.Send(command);

            _cache.RemoveData("employees");

            return Ok($"Employee with ID {id} deleted successfully");
        }
    }
}
