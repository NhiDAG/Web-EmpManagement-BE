using EmployeeManagement.Commands.Request;
using FluentValidation;

namespace EmployeeManagement.Validators
{
    public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
    {
        private bool ContainSpecialChar(string password)
        {
            return password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        public CreateEmployeeCommandValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name must not be empty!");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone must nnot be empty!")
                .MaximumLength(10).MinimumLength(10).WithMessage("Phone must has exactly 10 digits.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password field must not be empty!")
                .MinimumLength(6).WithMessage("Password must contain at least 6 characters")
                .Must(ContainSpecialChar).WithMessage("Password must contain at least 1 special character.");
        }
    }
}
