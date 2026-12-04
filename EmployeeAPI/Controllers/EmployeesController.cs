using EmployeeAPI.Application.DTOs;
using EmployeeAPI.Domain.Entities;
using EmployeeAPI.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Controllers
{
   
       
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext db;
        public EmployeesController(AppDbContext db) => this.db = db;

        private static EmployeeDto ToDto(Employee e) => new()
        {
            Id = e.Id,
            EmployeeCode = e.EmployeeCode,
            EmployeeName = e.EmployeeName,
            Gender = e.Gender,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            Designation = e.Designation,
            EmploymentType = e.EmploymentType,
            JoiningDate = e.JoiningDate,
            Salary = e.Salary,
            DepartmentId = e.DepartmentId,
            DepartmentName = e.Department?.Name,
            Address = new AddressDto
            {
                Street = e.Address?.Street ?? "",
                City = e.Address?.City ?? "",
                State = e.Address?.State ?? "",
                Pincode = e.Address?.Pincode ?? ""
            }
        };

        // READ ALL - Include(Department) = one-to-many, Include(Address) = one-to-one
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var list = db.Employees
                    .Include(e => e.Department)
                    .Include(e => e.Address)
                    .AsNoTracking()
                    .OrderByDescending(e => e.Id)
                    .ToList();
                return Ok(list.Select(ToDto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Unable to load employees: " + ex.Message);
            }
        }

        // READ ONE
        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            try
            {
                var e = db.Employees
                    .Include(x => x.Department)
                    .Include(x => x.Address)
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == id);
                if (e == null) return NotFound("Employee not found");
                return Ok(ToDto(e));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Unable to load employee: " + ex.Message);
            }
        }

        // CREATE (parent + child saved together)
        [HttpPost]
        public IActionResult Create(EmployeeDto dto)
        {
            try
            {
                if (db.Employees.Any(x => x.EmployeeCode == dto.EmployeeCode))
                    return Conflict("Employee ID already exists");

                var e = new Employee
                {
                    EmployeeCode = dto.EmployeeCode,
                    EmployeeName = dto.EmployeeName,
                    Gender = dto.Gender,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    Designation = dto.Designation,
                    EmploymentType = dto.EmploymentType,
                    JoiningDate = dto.JoiningDate,
                    Salary = dto.Salary,
                    DepartmentId = dto.DepartmentId,
                    Address = new EmployeeAddress
                    {
                        Street = dto.Address.Street,
                        City = dto.Address.City,
                        State = dto.Address.State,
                        Pincode = dto.Address.Pincode
                    }
                };
                db.Employees.Add(e);
                db.SaveChanges();

                db.Entry(e).Reference(x => x.Department).Load();
                return CreatedAtAction(nameof(Get), new { id = e.Id }, ToDto(e));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Unable to add employee: " + ex.Message);
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, EmployeeDto dto)
        {
            try
            {
                var e = db.Employees.Include(x => x.Address).FirstOrDefault(x => x.Id == id);
                if (e == null) return NotFound("Employee not found");

                if (db.Employees.Any(x => x.EmployeeCode == dto.EmployeeCode && x.Id != id))
                    return Conflict("Employee ID already exists");

                e.EmployeeCode = dto.EmployeeCode; e.EmployeeName = dto.EmployeeName;
                e.Gender = dto.Gender; e.Email = dto.Email; e.PhoneNumber = dto.PhoneNumber;
                e.Designation = dto.Designation; e.EmploymentType = dto.EmploymentType;
                e.JoiningDate = dto.JoiningDate; e.Salary = dto.Salary;
                e.DepartmentId = dto.DepartmentId;

                e.Address ??= new EmployeeAddress();
                e.Address.Street = dto.Address.Street; e.Address.City = dto.Address.City;
                e.Address.State = dto.Address.State; e.Address.Pincode = dto.Address.Pincode;

                db.SaveChanges();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Unable to update employee: " + ex.Message);
            }
        }

        // DELETE (child address is cascade deleted)
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var e = db.Employees.Find(id);
                if (e == null) return NotFound("Employee not found");

                db.Employees.Remove(e);
                db  .SaveChanges();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Unable to delete employee: " + ex.Message);
            }
        }
    }
}
