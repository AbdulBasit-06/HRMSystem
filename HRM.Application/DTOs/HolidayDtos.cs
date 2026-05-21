namespace HRM.Application.DTOs
{
    public class HolidayDto
    {
        public int HolidayId { get; set; }

        public DateTime Date { get; set; }

        public string? Name { get; set; }
    }

    public class CreateHolidayDto
    {
        public DateTime Date { get; set; }

        public string? Name { get; set; }
    }

    public class UpdateHolidayDto
    {
        public int HolidayId { get; set; }

        public DateTime Date { get; set; }

        public string? Name { get; set; }
    }
}