using MediatR;

namespace EmployeeManagement.Commands.Request
{
    public record LoginCommand : IRequest<string>
    {
        public string Email { get; set; }
        public string Password { get; set; }

        public LoginCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
