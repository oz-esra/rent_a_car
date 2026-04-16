using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rent_a_car.Data;
using rent_a_car.Models;

namespace rent_a_car.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbSeeder.AdminRole)]
public class VehiclesController : Controller
{
    private readonly ApplicationDbContext _db;
    public VehiclesController(ApplicationDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var list = await _db.Vehicles.OrderBy(v => v.Brand).ThenBy(v => v.Model).ToListAsync();
        return View(list);
    }

    public IActionResult Create() => View(new Vehicle());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle v)
    {
        if (!ModelState.IsValid) return View(v);
        _db.Vehicles.Add(v);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v is null) return NotFound();
        return View(v);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Vehicle v)
    {
        if (id != v.Id) return BadRequest();
        if (!ModelState.IsValid) return View(v);

        _db.Entry(v).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v is null) return NotFound();
        v.IsActive = !v.IsActive;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v is null) return NotFound();
        return View(v);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v is null) return NotFound();
        // Hard-delete yerine pasif et (veri kaybı olmasın)
        v.IsActive = false;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
