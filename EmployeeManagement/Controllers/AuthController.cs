using EmployeeManagement.Commands.Request;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeManagement.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        private readonly IEmployeeRepository  _employeeRepository;
        private readonly IJwtService _jwtService;

        public AuthController(IMediator mediator, IConfiguration configuration, IEmployeeRepository employeeRepository, IJwtService jwtService)
        {
            _mediator = mediator;
            _configuration = configuration;
            _employeeRepository = employeeRepository;
            _jwtService = jwtService;
        }

        [HttpGet("check-token")]
        public IActionResult CheckToken()
        {
            var token = Request.Cookies["token"];
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { message = "No token found" });
            }

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["token:Key"]);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

                var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var role = principal.FindFirst(ClaimTypes.Role)?.Value;

                return Ok(new { userId, role });
            }
            catch
            {
                return Unauthorized(new { message = "Invalid token" });
            }
        }

        //Test API
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("admin")]
        public IActionResult GetAdminData()
        {
            return Ok("This is admin data.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            try
            {
                var response = await _mediator.Send(command);

                if (string.IsNullOrEmpty(response))
                {
                    return Unauthorized("Invalid credentials");
                }

                return Ok(new { token = response });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized("Invalid credentials");
            }
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            var expiredCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(-1)
            };

            Response.Cookies.Append("token", "", expiredCookieOptions);
            Response.Cookies.Append("refreshToken", "", expiredCookieOptions);

            return Ok(new { message = "Logged out successfully" });
        }

        [Authorize]
        [HttpPost("refresh-token")]
        public IActionResult RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            var accessToken = Request.Cookies["token"];

            var principal = _jwtService.GetPrincipalFromExpiredToken(accessToken);
            if(principal == null)
                return Unauthorized();

            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = _employeeRepository.GetEmployeeByIdAsync(userId).Result;
            if(user == null) 
                return Unauthorized();

            var newAccessToken = _jwtService.GenerateToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            Response.Cookies.Append("token", newAccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(2)
            });

            Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return Ok(new { accessToken = newAccessToken });

        }
    }
}
