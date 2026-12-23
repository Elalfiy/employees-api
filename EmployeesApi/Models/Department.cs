using System.ComponentModel.DataAnnotations;

namespace EmployeesApi.Models
{
    public class Department
    {
        public int Id { get; set; }

        [MaxLength(60)]
        public string Name { get; set; } = string.Empty;

        public List<Employee> Employees { get; set; } = new();
    }
}
