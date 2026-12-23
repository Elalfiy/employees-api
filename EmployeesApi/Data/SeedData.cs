using EmployeesApi.Models;

namespace EmployeesApi.Data
{
    public static class SeedData
    {
        public static void Add(AppDbContext db)
        {
            if (db.Users.Any())
                return;

            // test account
            db.Users.Add(new AppUser
            {
                FullName = "Youssef Elalfy",
                Email = "youssefelalfiy1@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
            });

            var it = new Department { Name = "IT" };
            var hr = new Department { Name = "HR" };
            var sales = new Department { Name = "Sales" };
            var acc = new Department { Name = "Accounting" };
            db.Departments.AddRange(it, hr, sales, acc);

            db.Employees.AddRange(
                new Employee { FullName = "Youssef Elalfy", Email = "youssefelalfiy1@gmail.com", Phone = "01000000000", JobTitle = "Software Developer", Salary = 18000, HireDate = new DateTime(2025, 9, 1), Department = it },
                new Employee { FullName = "Test Employee 1", Email = "employee1@test.com", Phone = "01000000001", JobTitle = "Support", Salary = 9000, HireDate = new DateTime(2024, 3, 10), Department = it },
                new Employee { FullName = "Test Employee 2", Email = "employee2@test.com", Phone = "01000000002", JobTitle = "Recruiter", Salary = 10000, HireDate = new DateTime(2023, 6, 15), Department = hr },
                new Employee { FullName = "Test Employee 3", Email = "employee3@test.com", Phone = "01000000003", JobTitle = "Sales Agent", Salary = 8000, HireDate = new DateTime(2025, 1, 20), Department = sales },
                new Employee { FullName = "Test Employee 4", Email = "employee4@test.com", Phone = "01000000004", JobTitle = "Accountant", Salary = 12000, HireDate = new DateTime(2022, 11, 5), Department = acc, IsActive = false }
            );

            db.SaveChanges();
        }
    }
}
