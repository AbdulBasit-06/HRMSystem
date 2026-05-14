namespace HRM.Application.DTOs
{
    // =========================
    // SALARY (READ)
    // =========================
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

    // =========================
    // CREATE SALARY
    // =========================
    public class CreateSalaryDto
    {
        public int EmpId { get; set; }

        public decimal BasicSalary { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }
    }

    // =========================
    // UPDATE SALARY
    // =========================
    public class UpdateSalaryDto
    {
        public int SalaryId { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal NetSalary { get; set; }
    }
}