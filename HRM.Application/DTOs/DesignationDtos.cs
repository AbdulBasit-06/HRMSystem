namespace HRM.Application.DTOs
{
    // =========================
    // DESIGNATION (READ)
    // =========================
    public class DesignationDto
    {
        public int DesignationId { get; set; }

        public string Name { get; set; } = null!;
    }

    // =========================
    // CREATE DESIGNATION
    // =========================
    public class CreateDesignationDto
    {
        public string Name { get; set; } = null!;
    }

    // =========================
    // UPDATE DESIGNATION
    // =========================
    public class UpdateDesignationDto
    {
        public int DesignationId { get; set; }

        public string Name { get; set; } = null!;
    }
}