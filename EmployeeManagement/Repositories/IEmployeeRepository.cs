using EmployeeManagement.Model.Entity;

namespace EmployeeManagement.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployeeAsync(int pageNumber, int pageSize);
        Task<Employee> GetEmployeeByIdAsync(string id);
        Task CreateEmployeeAsync(Employee employee);
        Task UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(string id);
        Task<bool> CheckPasswordExistsAsync(string password);
        Task<Employee> GetEmployeeByEmailAsync(string email);
        Task<bool> IsEmailExistsAsync(string email);
        Task<bool> IsPhoneExistsAsync(string phone);
    }
}
