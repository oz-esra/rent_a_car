using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rent_a_car.Data;
using rent_a_car.Models;
using rent_a_car.ViewModels;

namespace rent_a_car.Controllers;

[Authorize]
public class RentalsController : Controller
{
    private readonly ApplicationDbContext _db;

    public RentalsController(ApplicationDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> Rent(int vehicleId)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == vehicleId && v.IsActive);
        if (vehicle is null) return NotFound();

        var now = DateTime.Now;
        var start = new DateTime(now.Year, now.Month, now.Day, Math.Min(now.Hour + 1, 23), 0, 0);
        var end = start.AddDays(1);

        ViewBag.Vehicle = vehicle;
        return View(new RentCreateVm
        {
            VehicleId = vehicleId,
            PickupLocation = "ADA",
            DropoffLocation = "ADA",
            PickupDateTime = start,
            DropoffDateTime = end
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(RentCreateVm vm)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == vm.VehicleId && v.IsActive);
        if (vehicle is null) return NotFound();

        if (vm.DropoffDateTime <= vm.PickupDateTime)
            ModelState.AddModelError(nameof(vm.DropoffDateTime), "Teslim tarihi alış tarihinden sonra olmalıdır.");

        if (!ModelState.IsValid)
        {
            ViewBag.Vehicle = vehicle;
            return View(vm);
        }

        var totalDays = Math.Ceiling((vm.DropoffDateTime - vm.PickupDateTime).TotalDays);
        totalDays = Math.Max(1, totalDays);
        var total = (decimal)totalDays * vehicle.DailyPrice;

        var pay = new PaymentVm
        {
            VehicleId = vm.VehicleId,
            PickupDateTime = vm.PickupDateTime,
            DropoffDateTime = vm.DropoffDateTime,
            PickupLocation = vm.PickupLocation,
            DropoffLocation = vm.DropoffLocation,
            TotalAmount = total
        };

        TempData["VehicleName"] = $"{vehicle.Brand} {vehicle.Model}";
        return View("Payment", pay);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Payment(PaymentVm vm)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == vm.VehicleId && v.IsActive);
        if (vehicle is null) return NotFound();

        if (!TryParseMonthYear(vm.ExpiryMonthYear, out var expMonth, out var expYear))
            ModelState.AddModelError(nameof(vm.ExpiryMonthYear), "Son kullanma tarihi ay/yıl formatında olmalıdır.");

        if (vm.DropoffDateTime <= vm.PickupDateTime)
            ModelState.AddModelError(nameof(vm.DropoffDateTime), "Teslim tarihi alış tarihinden sonra olmalıdır.");

        if (!ModelState.IsValid)
        {
            TempData["VehicleName"] = $"{vehicle.Brand} {vehicle.Model}";
            return View(vm);
        }

        // Demo ödeme: başarılı kabul ediyoruz.
        var last4 = vm.CardNumber.Length >= 4 ? vm.CardNumber[^4..] : vm.CardNumber;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        if (vm.SaveCard)
        {
            var exists = await _db.PaymentCards.AnyAsync(c => c.UserId == userId && c.Last4 == last4 && c.ExpiryMonth == expMonth && c.ExpiryYear == expYear && c.CardholderName == vm.CardholderName);
            if (!exists)
            {
                _db.PaymentCards.Add(new PaymentCard
                {
                    UserId = userId,
                    CardholderName = vm.CardholderName,
                    Last4 = last4,
                    ExpiryMonth = expMonth,
                    ExpiryYear = expYear
                });
            }
        }

        // Kiralama: ödeme sonrası direkt CONFIRMED
        var totalDays = Math.Ceiling((vm.DropoffDateTime - vm.PickupDateTime).TotalDays);
        totalDays = Math.Max(1, totalDays);
        var total = (decimal)totalDays * vehicle.DailyPrice;

        var rental = new Rental
        {
            UserId = userId,
            VehicleId = vm.VehicleId,
            PickupDateTime = vm.PickupDateTime,
            DropoffDateTime = vm.DropoffDateTime,
            PickupLocation = vm.PickupLocation,
            DropoffLocation = vm.DropoffLocation,
            TotalAmount = total,
            Status = RentalStatus.Confirmed
        };

        _db.Rentals.Add(rental);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(MyRentals));
    }

    public async Task<IActionResult> MyRentals()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var now = DateTime.Now;

        var current = await _db.Rentals
            .Include(r => r.Vehicle)
            .Where(r => r.UserId == userId && r.Status == RentalStatus.Confirmed && r.DropoffDateTime >= now)
            .OrderByDescending(r => r.PickupDateTime)
            .ToListAsync();

        ViewBag.PastCount = await _db.Rentals.CountAsync(r => r.UserId == userId && r.Status == RentalStatus.Confirmed && r.DropoffDateTime < now);
        return View(current);
    }

    public async Task<IActionResult> Past()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var now = DateTime.Now;

        var past = await _db.Rentals
            .Include(r => r.Vehicle)
            .Where(r => r.UserId == userId && r.Status == RentalStatus.Confirmed && r.DropoffDateTime < now)
            .OrderByDescending(r => r.DropoffDateTime)
            .ToListAsync();
        return View(past);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var rental = await _db.Rentals.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (rental is null) return NotFound();

        rental.Status = RentalStatus.CancelledNoRefund;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(MyRentals));
    }

    private static bool TryParseMonthYear(string input, out int month, out int year)
    {
        month = 0; year = 0;
        var parts = input.Split('-');
        if (parts.Length != 2) return false;
        if (!int.TryParse(parts[0], out year)) return false;
        if (!int.TryParse(parts[1], out month)) return false;
        return month >= 1 && month <= 12;
    }
}
