namespace HRM.Application.DTOs
{
    // =========================
    // HOLIDAY (READ)
    // =========================
    public class HolidayDto
    {
        public int HolidayId { get; set; }

        public DateTime Date { get; set; }

        public string? Name { get; set; }
    }

    // =========================
    // CREATE HOLIDAY
    // =========================
    public class CreateHolidayDto
    {
        public DateTime Date { get; set; }

        public string? Name { get; set; }
    }

    // =========================
    // UPDATE HOLIDAY
    // =========================
    public class UpdateHolidayDto
    {
        public int HolidayId { get; set; }

        public DateTime Date { get; set; }

        public string? Name { get; set; }
    }
}