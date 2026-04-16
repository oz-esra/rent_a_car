using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rent_a_car.Data;
using rent_a_car.Models;
using rent_a_car.ViewModels;

namespace rent_a_car.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbSeeder.AdminRole)]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    public DashboardController(ApplicationDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;

        var vm = new AdminDashboardVm
        {
            ActiveVehicles = await _db.Vehicles.CountAsync(v => v.IsActive),
            TotalRentals = await _db.Rentals.CountAsync(),
            ActiveRentals = await _db.Rentals.CountAsync(r => r.Status == RentalStatus.Confirmed && r.DropoffDateTime >= now),
            DueToday = await _db.Rentals.CountAsync(r => r.Status == RentalStatus.Confirmed && r.DropoffDateTime.Date == now.Date),

            // Landing page should also show core rental/vehicle info (what is rented, recent operations, etc.).
            ActiveRentalList = await _db.Rentals
                .Include(r => r.Vehicle)
                .Include(r => r.User)
                .Where(r => r.Status == RentalStatus.Confirmed && r.DropoffDateTime >= now)
                .OrderBy(r => r.PickupDateTime)
                .Take(15)
                .ToListAsync(),

            RecentRentalList = await _db.Rentals
                .Include(r => r.Vehicle)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAtUtc)
                .Take(15)
                .ToListAsync(),

            RecentVehicles = await _db.Vehicles
                .OrderByDescending(v => v.Id)
                .Take(12)
                .ToListAsync()
        };

        return View(vm);
    }
}
