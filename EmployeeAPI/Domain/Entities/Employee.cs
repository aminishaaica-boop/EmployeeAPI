namespace EmployeeAPI.Domain.Entities
{
 

    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public decimal Salary { get; set; }

        // CHILD in One-to-Many (Department -> Employees)
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // PARENT in One-to-One (Employee -> Address)
        public EmployeeAddress? Address { get; set; }
    }
}