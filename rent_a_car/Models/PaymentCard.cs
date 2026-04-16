using System.ComponentModel.DataAnnotations;
using rent_a_car.Data;

namespace rent_a_car.Models;

// GERÇEK KART NUMARASI KAYDEDİLMEZ. Sadece last4 + ay/yıl + kart sahibi adı.
public class PaymentCard
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required, StringLength(60)]
    public string CardholderName { get; set; } = string.Empty;

    [Required, StringLength(4)]
    public string Last4 { get; set; } = string.Empty;

    [Range(1, 12)]
    public int ExpiryMonth { get; set; }

    [Range(2020, 2100)]
    public int ExpiryYear { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
