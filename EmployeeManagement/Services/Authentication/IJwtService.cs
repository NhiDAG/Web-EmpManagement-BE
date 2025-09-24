using EmployeeManagement.Model.Entity;
using System.Security.Claims;

namespace EmployeeManagement.Services.Authentication
{
    public interface IJwtService
    {
        string GenerateToken(Employee user);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidationToken(string token);
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token); 

    }
}
