using System.ComponentModel.DataAnnotations;

namespace rent_a_car.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Model { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Type { get; set; }

    [StringLength(20)]
    public string? Fuel { get; set; } // gasoline, diesel, hybrid

    [StringLength(20)]
    public string? Gear { get; set; } // manual, auto

    public int Year { get; set; }

    [StringLength(30)]
    public string? Color { get; set; }

    [Range(0, 1000000)]
    public decimal DailyPrice { get; set; }

    [Url, StringLength(400)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
}
