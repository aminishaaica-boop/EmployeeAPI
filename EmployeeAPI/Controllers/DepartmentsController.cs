using EmployeeAPI.Application.DTOs;
using EmployeeAPI.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Controllers
{
    

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DepartmentsController(AppDbContext db) => _db = db;

        // Parent (Department) with its children (Employees) using Include
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var list = _db.Departments
                    .Include(d => d.Employees)
                    .AsNoTracking()
                    .ToList()
                    .Select(d => new DepartmentDto { Id = d.Id, Name = d.Name, EmployeeCount = d.Employees.Count });
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Unable to load departments: " + ex.Message);
            }
        }
    }
}
