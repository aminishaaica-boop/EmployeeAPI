using System.ComponentModel.DataAnnotations;

namespace EmployeeAPI.Application.DTOs
{
   
    public class LoginDto
    {
        [Required] public string Username { get; set; } = "";
        [Required] public string Password { get; set; } = "";
    }

    public class AddressDto
    {
        [Required] public string Street { get; set; } = "";
        [Required] public string City { get; set; } = "";
        [Required] public string State { get; set; } = "";
        [Required] public string Pincode { get; set; } = "";
    }

    public class EmployeeDto
    {
        public int Id { get; set; }
        [Required] public string EmployeeCode { get; set; } = "";
        [Required] public string EmployeeName { get; set; } = "";
        [Required] public string Gender { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, RegularExpression(@"^\d{10}$")] public string PhoneNumber { get; set; } = "";
        [Required] public string Designation { get; set; } = "";
        [Required] public string EmploymentType { get; set; } = "";
        [Required] public DateTime JoiningDate { get; set; }
        [Range(1, double.MaxValue)] public decimal Salary { get; set; }
        [Required] public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        [Required] public AddressDto Address { get; set; } = new();
    }

    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int EmployeeCount { get; set; }
    }
}
