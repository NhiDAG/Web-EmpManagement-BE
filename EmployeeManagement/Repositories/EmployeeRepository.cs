using EmployeeManagement.Connection;
using EmployeeManagement.Model.Entity;
using MongoDB.Driver;

namespace EmployeeManagement.Repositories
{
    namespace EmployeeManagement.Repositories
    {
        public class EmployeeRepository : IEmployeeRepository
        {
            private readonly IMongoCollection<Employee> _employee;

            public EmployeeRepository(MongoDBContext database)
            {
                _employee = database.Database.GetCollection<Employee>("employee");
            }

            public async Task<IEnumerable<Employee>> GetAllEmployeeAsync(int pageNumber, int pageSize)
                => await _employee.Find(FilterDefinition<Employee>.Empty).Skip((pageNumber - 1)* pageSize).Limit(pageSize).ToListAsync();

            public async Task<Employee> GetEmployeeByIdAsync(string id)
                => await _employee.Find(x => x.Id == id).FirstOrDefaultAsync();

            public async Task CreateEmployeeAsync(Employee employee)
                => await _employee.InsertOneAsync(employee);

            public async Task UpdateEmployeeAsync(Employee employee)
                => await _employee.ReplaceOneAsync(x => x.Id == employee.Id, employee);

            public async Task DeleteEmployeeAsync(string id)
                => await _employee.DeleteOneAsync(x => x.Id == id);
            public async Task<bool> CheckPasswordExistsAsync(string password)
                => await _employee.Find(e => e.Password == password).AnyAsync();

            public async Task<Employee> GetEmployeeByEmailAsync(string email)
                => await _employee.Find(x => x.Email == email).FirstOrDefaultAsync();

            public async Task<bool> IsEmailExistsAsync(string email)
                => await _employee.Find(x => x.Email == email).AnyAsync();
            
            public async Task<bool> IsPhoneExistsAsync(string phone)
                => await _employee.Find(x => x.Phone == phone).AnyAsync();

        }
    }
}
