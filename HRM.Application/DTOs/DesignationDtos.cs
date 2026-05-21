namespace HRM.Application.DTOs
{
    public class DesignationDto
    {
        public int DesignationId { get; set; }

        public string Name { get; set; } = null!;
    }

    public class CreateDesignationDto
    {
        public string Name { get; set; } = null!;
    }

    public class UpdateDesignationDto
    {
        public int DesignationId { get; set; }

        public string Name { get; set; } = null!;
    }
}