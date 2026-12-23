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
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public DepartmentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Departments
                .OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name, employees = x.Employees.Count })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Add(DepartmentDto dto)
        {
            var name = dto.Name.Trim();
            if (await _db.Departments.AnyAsync(x => x.Name == name))
                return BadRequest(new { message = "This department already exists" });

            var d = new Department { Name = name };
            _db.Departments.Add(d);
            await _db.SaveChangesAsync();

            return Ok(new { d.Id, d.Name, employees = 0 });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, DepartmentDto dto)
        {
            var d = await _db.Departments.FindAsync(id);
            if (d == null) return NotFound(new { message = "Department not found" });

            var name = dto.Name.Trim();
            if (await _db.Departments.AnyAsync(x => x.Name == name && x.Id != id))
                return BadRequest(new { message = "This department already exists" });

            d.Name = name;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var d = await _db.Departments.FindAsync(id);
            if (d == null) return NotFound(new { message = "Department not found" });

            if (await _db.Employees.AnyAsync(x => x.DepartmentId == id))
                return BadRequest(new { message = "Move the employees first, this department is not empty" });

            _db.Departments.Remove(d);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
