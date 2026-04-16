using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rent_a_car.Data;

namespace rent_a_car.Controllers.Api;

[ApiController]
[Route("api/vehicles")]
public class VehiclesApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public VehiclesApiController(ApplicationDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var list = await _db.Vehicles
            .Where(v => v.IsActive)
            .OrderBy(v => v.Brand).ThenBy(v => v.Model)
            .Select(v => new
            {
                id = v.Id,
                brand = v.Brand,
                model = v.Model,
                type = v.Type,
                fuel = v.Fuel,
                gear = v.Gear,
                year = v.Year,
                color = v.Color,
                price = v.DailyPrice,
                image = v.ImageUrl
            })
            .ToListAsync();

        return Ok(list);
    }
}