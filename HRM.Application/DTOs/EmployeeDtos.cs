namespace HRM.Application.DTOs
{
    public class EmployeeDto
    {
        public int EmpId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public DateTime JoinDate { get; set; }
    }

    public class CreateEmployeeDto
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
    }

    public class UpdateEmployeeDto
    {
        public int EmpId { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public int StatusId { get; set; }
    }
}