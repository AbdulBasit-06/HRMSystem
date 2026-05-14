namespace HRM.Application.DTOs
{
    // =========================
    // DEPARTMENT (READ)
    // =========================
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; } = null!;
    }

    // =========================
    // CREATE DEPARTMENT
    // =========================
    public class CreateDepartmentDto
    {
        public string Name { get; set; } = null!;
    }

    // =========================
    // UPDATE DEPARTMENT
    // =========================
    public class UpdateDepartmentDto
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; } = null!;
    }
}