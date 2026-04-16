using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rent_a_car.Data;

namespace rent_a_car.Controllers;

public class VehiclesController : Controller
{
    private readonly ApplicationDbContext _db;
    public VehiclesController(ApplicationDbContext db) { _db = db; }

    // Araçlar DB'den çekilir
    public async Task<IActionResult> Index()
    {
        var vehicles = await _db.Vehicles.Where(v => v.IsActive).OrderBy(v => v.Brand).ThenBy(v => v.Model).ToListAsync();
        return View(vehicles);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id && v.IsActive);
        if (vehicle is null) return NotFound();
        return View(vehicle);
    }
}
