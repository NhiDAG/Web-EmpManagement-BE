namespace EmployeeManagement.Model.DTO
{
    public class EmployeeDTO
    {
        public string Id { get; set; }  
        public string Name { get; set; } 
        public string Gender { get; set; } 
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;
        public string? Role { get; set; }
        public decimal? Salary { get; set; }

    }
}
