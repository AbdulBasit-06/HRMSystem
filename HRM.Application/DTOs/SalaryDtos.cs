namespace HRM.Application.DTOs
{
    public class SalaryDto
    {
        public int SalaryId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public decimal BasicSalary { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal NetSalary { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class CreateSalaryDto
    {
        public int EmpId { get; set; }

        public decimal BasicSalary { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }
    }

    public class UpdateSalaryDto
    {
        public int SalaryId { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal NetSalary { get; set; }
    }
}