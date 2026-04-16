using Microsoft.AspNetCore.Identity;

namespace rent_a_car.Data;

// Uygulama kullanıcısı: Profil bilgileri DB'de saklanır.
public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? NationalId { get; set; } // opsiyonel (TC vb.)

    public string? AddressLine { get; set; }
    public string? City { get; set; }
}
