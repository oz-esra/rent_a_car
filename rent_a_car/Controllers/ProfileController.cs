using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using rent_a_car.Data;
using rent_a_car.ViewModels;

namespace rent_a_car.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(UserManager<ApplicationUser> userManager) { _userManager = userManager; }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        return View(new ProfileVm
        {
            Email = user.Email ?? "",
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            AddressLine = user.AddressLine,
            City = user.City
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileVm vm)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        if (!ModelState.IsValid) return View(vm);

        // Email güncelleme (login için userName = email kullanıyoruz)
        if (!string.Equals(user.Email, vm.Email, StringComparison.OrdinalIgnoreCase))
        {
            user.Email = vm.Email;
            user.UserName = vm.Email;
            user.EmailConfirmed = true;
        }

        user.FirstName = vm.FirstName;
        user.LastName = vm.LastName;
        user.PhoneNumber = vm.PhoneNumber;
        user.AddressLine = vm.AddressLine;
        user.City = vm.City;

        var res = await _userManager.UpdateAsync(user);
        if (!res.Succeeded)
        {
            foreach (var e in res.Errors)
                ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }

        TempData["ok"] = "Profil güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
