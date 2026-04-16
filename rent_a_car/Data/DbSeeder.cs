using Microsoft.AspNetCore.Identity;
using rent_a_car.Models;

namespace rent_a_car.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // DB oluştur (Migration yoksa bile çalışsın)
        await db.Database.EnsureCreatedAsync();

        // Roller
        if (!await roleManager.RoleExistsAsync(AdminRole))
            await roleManager.CreateAsync(new IdentityRole(AdminRole));
        if (!await roleManager.RoleExistsAsync(UserRole))
            await roleManager.CreateAsync(new IdentityRole(UserRole));

        // Admin hesabı (ilk kurulum)
        const string adminEmail = "admin@easyrent.local";
        const string adminPass = "Admin123!";
        var admin = await userManager.FindByEmailAsync(adminEmail);

        // Admin kullanıcı yoksa oluştur, varsa da rolünü garanti altına al.
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "EasyRent",
                LastName = "Admin"
            };

            var createRes = await userManager.CreateAsync(admin, adminPass);
            if (createRes.Succeeded)
                await userManager.AddToRoleAsync(admin, AdminRole);
        }
        else
        {
            if (!await userManager.IsInRoleAsync(admin, AdminRole))
                await userManager.AddToRoleAsync(admin, AdminRole);
        }

        // Örnek araçlar (DB boşsa)
        if (!db.Vehicles.Any())
        {
            db.Vehicles.AddRange(
                new Vehicle { Brand = "Renault", Model = "Clio", Type = "Hatchback", Fuel = "gasoline", Gear = "manual", Year = 2023, Color = "white", DailyPrice = 900, ImageUrl = "https://images.unsplash.com/photo-1619767886558-efdc259cde1a?auto=format&fit=crop&w=800&q=80" },
                new Vehicle { Brand = "Fiat", Model = "Egea", Type = "Sedan", Fuel = "diesel", Gear = "manual", Year = 2022, Color = "white", DailyPrice = 1100, ImageUrl = "https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?auto=format&fit=crop&w=800&q=80" },
                new Vehicle { Brand = "Peugeot", Model = "3008", Type = "SUV", Fuel = "diesel", Gear = "auto", Year = 2024, Color = "gray", DailyPrice = 2500, ImageUrl = "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?auto=format&fit=crop&w=800&q=80" },
                new Vehicle { Brand = "Toyota", Model = "Corolla", Type = "Sedan", Fuel = "hybrid", Gear = "auto", Year = 2023, Color = "blue", DailyPrice = 1800, ImageUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=800&q=80" },
                new Vehicle { Brand = "BMW", Model = "520i", Type = "Sedan", Fuel = "gasoline", Gear = "auto", Year = 2024, Color = "black", DailyPrice = 4200, ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980adade?auto=format&fit=crop&w=800&q=80" }
            );
            await db.SaveChangesAsync();
        }
    }
}
