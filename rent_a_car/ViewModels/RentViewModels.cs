using System.ComponentModel.DataAnnotations;

namespace rent_a_car.ViewModels;

public class RentCreateVm
{
    public int VehicleId { get; set; }

    [Required]
    public string PickupLocation { get; set; } = "ADA";

    [Required]
    public string DropoffLocation { get; set; } = "ADA";

    [Required, DataType(DataType.DateTime)]
    public DateTime PickupDateTime { get; set; }

    [Required, DataType(DataType.DateTime)]
    public DateTime DropoffDateTime { get; set; }
}

public class PaymentVm
{
    public int VehicleId { get; set; }
    public DateTime PickupDateTime { get; set; }
    public DateTime DropoffDateTime { get; set; }
    public string PickupLocation { get; set; } = "ADA";
    public string DropoffLocation { get; set; } = "ADA";
    public decimal TotalAmount { get; set; }

    // Yeni kart ekleme (input validation)
    [Required, StringLength(60)]
    [RegularExpression(@"^[A-Za-zÇĞİÖŞÜçğıöşü ]+$", ErrorMessage = "Kart sahibinin adı sadece harf ve boşluk içermelidir.")]
    public string CardholderName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{13,19}$", ErrorMessage = "Kart numarası sadece rakam olmalı ve 13-19 hane olmalıdır.")]
    public string CardNumber { get; set; } = string.Empty;

    // Ay/Yıl için input type=month kullanacağız; burada parse edip Month/Year'a yazıyoruz.
    [Required]
    public string ExpiryMonthYear { get; set; } = string.Empty; // yyyy-MM

    [Required]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV 3 veya 4 haneli olmalıdır.")]
    public string Cvv { get; set; } = string.Empty;

    public bool SaveCard { get; set; } = true;
}

public class ProfileVm
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(50)]
    public string? FirstName { get; set; }
    [StringLength(50)]
    public string? LastName { get; set; }
    [Phone]
    public string? PhoneNumber { get; set; }
    public string? AddressLine { get; set; }
    public string? City { get; set; }
}
