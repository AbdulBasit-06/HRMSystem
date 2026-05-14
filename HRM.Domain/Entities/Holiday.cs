using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Holiday
{
    [Key]
    public int HolidayId { get; set; }

    public DateTime Date { get; set; }
    public string? Name { get; set; }
}