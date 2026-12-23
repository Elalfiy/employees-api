using System.ComponentModel.DataAnnotations;

namespace EmployeesApi.Models
{
    // the HR user who manages the employees
    public class AppUser
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
    }
}
