using EmployeeManagement.Model.Entity;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Commands.Request
{
    public record CreateEmployeeCommand : IRequest<Employee>
    {
        [Required, StringLength(100)]
        public string Name { get; set; }
        [RegularExpression("^(Male|Female)$", ErrorMessage = "Gender must be 'Male' or 'Female'.")]
        public string Gender { get; set; }
        [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be exactly 10 digits.")]
        public string Phone { get; set; }
        [Required]
        public string Password { get; set; }
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;
    }
}

