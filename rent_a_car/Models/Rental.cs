using System.ComponentModel.DataAnnotations;
using rent_a_car.Data;

namespace rent_a_car.Models;

public enum RentalStatus
{
    Confirmed = 1,
    CancelledNoRefund = 2
}

public class Rental
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required]
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required]
    public DateTime PickupDateTime { get; set; }

    [Required]
    public DateTime DropoffDateTime { get; set; }

    [StringLength(50)]
    public string? PickupLocation { get; set; }

    [StringLength(50)]
    public string? DropoffLocation { get; set; }

    [Range(0, 1000000)]
    public decimal TotalAmount { get; set; }

    public RentalStatus Status { get; set; } = RentalStatus.Confirmed;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
