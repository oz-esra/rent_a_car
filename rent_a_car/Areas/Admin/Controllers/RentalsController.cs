using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rent_a_car.Data;
using rent_a_car.Models;

namespace rent_a_car.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbSeeder.AdminRole)]
public class RentalsController : Controller
{
    private readonly ApplicationDbContext _db;
    public RentalsController(ApplicationDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var list = await _db.Rentals
            .Include(r => r.Vehicle)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkCancelled(int id)
    {
        var rental = await _db.Rentals.FirstOrDefaultAsync(r => r.Id == id);
        if (rental is null) return NotFound();
        rental.Status = RentalStatus.CancelledNoRefund;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
