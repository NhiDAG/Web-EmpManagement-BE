using EmployeeManagement.Commands.Request;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authentication;

namespace EmployeeManagement.Commands.Handlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IJwtService _jwtService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginCommandHandler(IEmployeeRepository employeeRepository, IJwtService jwtService, IHttpContextAccessor httpContextAccessor)
        {
            _employeeRepository = employeeRepository;
            _jwtService = jwtService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _employeeRepository.GetEmployeeByEmailAsync(request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                throw new AuthenticationFailureException("Invalid credentials");

            var token = _jwtService.GenerateToken(user);

            var response = _httpContextAccessor.HttpContext.Response;
            response.Cookies.Append("token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(1)
            });

            var refreshToken = _jwtService.GenerateRefreshToken();

            response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return token;
        }
    }

}
