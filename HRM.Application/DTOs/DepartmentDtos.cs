namespace HRM.Application.DTOs
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; } = null!;
    }

    public class CreateDepartmentDto
    {
        public string Name { get; set; } = null!;
    }

    public class UpdateDepartmentDto
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; } = null!;
    }
}