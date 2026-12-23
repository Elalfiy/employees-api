using EmployeesApi.Data;
using EmployeesApi.DTOs;
using EmployeesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public EmployeesController(AppDbContext db)
        {
            _db = db;
        }

        // search by name or job, filter by department, 10 in every page
        [HttpGet]
        public async Task<IActionResult> GetAll(string? search, int? departmentId, bool? active, int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 10;

            var q = _db.Employees.Include(x => x.Department).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(x => x.FullName.ToLower().Contains(s) || x.JobTitle.ToLower().Contains(s));
            }
            if (departmentId != null) q = q.Where(x => x.DepartmentId == departmentId);
            if (active != null) q = q.Where(x => x.IsActive == active);

            var total = await q.CountAsync();
            var items = await q.OrderBy(x => x.FullName)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(x => ToDto(x))
                .ToListAsync();

            return Ok(new PageDto<EmployeeReadDto> { Items = items, Page = page, PageSize = pageSize, Total = total });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var e = await _db.Employees.Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return NotFound(new { message = "Employee not found" });

            return Ok(ToDto(e));
        }

        [HttpPost]
        public async Task<IActionResult> Add(EmployeeDto dto)
        {
            var error = await Check(dto, 0);
            if (error != null) return BadRequest(new { message = error });

            var e = new Employee();
            Fill(e, dto);
            _db.Employees.Add(e);
            await _db.SaveChangesAsync();

            await _db.Entry(e).Reference(x => x.Department).LoadAsync();
            return CreatedAtAction(nameof(Get), new { id = e.Id }, ToDto(e));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, EmployeeDto dto)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return NotFound(new { message = "Employee not found" });

            var error = await Check(dto, id);
            if (error != null) return BadRequest(new { message = error });

            Fill(e, dto);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return NotFound(new { message = "Employee not found" });

            _db.Employees.Remove(e);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("stats")]
        public async Task<IActionResult> Stats()
        {
            var byDept = await _db.Departments
                .Select(d => new
                {
                    department = d.Name,
                    count = d.Employees.Count(x => x.IsActive),
                    totalSalary = d.Employees.Where(x => x.IsActive).Sum(x => (decimal?)x.Salary) ?? 0
                })
                .OrderByDescending(x => x.count)
                .ToListAsync();

            var active = _db.Employees.Where(x => x.IsActive);
            return Ok(new
            {
                total = await _db.Employees.CountAsync(),
                active = await active.CountAsync(),
                averageSalary = await active.AnyAsync() ? Math.Round(await active.AverageAsync(x => x.Salary), 2) : 0,
                departments = byDept
            });
        }

        private async Task<string?> Check(EmployeeDto dto, int id)
        {
            if (!await _db.Departments.AnyAsync(x => x.Id == dto.DepartmentId))
                return "Department not found";

            var email = dto.Email.Trim().ToLower();
            if (await _db.Employees.AnyAsync(x => x.Email == email && x.Id != id))
                return "This email is used by another employee";

            if (dto.HireDate.Date > DateTime.Today)
                return "Hire date can't be in the future";

            return null;
        }

        private static void Fill(Employee e, EmployeeDto dto)
        {
            e.FullName = dto.FullName.Trim();
            e.Email = dto.Email.Trim().ToLower();
            e.Phone = dto.Phone.Trim();
            e.JobTitle = dto.JobTitle.Trim();
            e.Salary = dto.Salary;
            e.HireDate = dto.HireDate.Date;
            e.IsActive = dto.IsActive;
            e.DepartmentId = dto.DepartmentId;
        }

        private static EmployeeReadDto ToDto(Employee x) => new EmployeeReadDto
        {
            Id = x.Id,
            FullName = x.FullName,
            Email = x.Email,
            Phone = x.Phone,
            JobTitle = x.JobTitle,
            Salary = x.Salary,
            HireDate = x.HireDate,
            IsActive = x.IsActive,
            DepartmentId = x.DepartmentId,
            DepartmentName = x.Department != null ? x.Department.Name : ""
        };
    }
}
