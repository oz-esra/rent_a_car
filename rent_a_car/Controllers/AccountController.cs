using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using rent_a_car.Data;
using rent_a_car.ViewModels;

namespace rent_a_car.Controllers;

public class AccountController : Controller
{
    private const string RegisterCaptchaSessionKey = "RegisterCaptchaAnswer";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginVm());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(vm);
        }

        // Eğer güvenli bir returnUrl geldiyse önce onu kullan.
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        // Rol bazlı yönlendirme (Admin => Admin Panel, User => kullanıcı arayüzü)
        var user = await _userManager.FindByEmailAsync(vm.Email);
        if (user is not null)
        {
            if (await _userManager.IsInRoleAsync(user, DbSeeder.AdminRole))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        // Kullanıcı arayüzü: profil sayfasına yönlendir (istersen Home/Index yapılabilir)
        return RedirectToAction("Index", "Profile");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        var (question, answer) = GenerateCaptcha();
        HttpContext.Session.SetInt32(RegisterCaptchaSessionKey, answer);
        ViewBag.CaptchaQuestion = question;
        return View(new RegisterVm());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        // Robot doğrulama (basit matematik)
        var expected = HttpContext.Session.GetInt32(RegisterCaptchaSessionKey);
        if (expected is null || vm.CaptchaAnswer != expected)
            ModelState.AddModelError(nameof(RegisterVm.CaptchaAnswer), "Robot doğrulaması hatalı. Lütfen işlemi tekrar deneyin.");

        if (!ModelState.IsValid)
        {
            var (q, a) = GenerateCaptcha();
            HttpContext.Session.SetInt32(RegisterCaptchaSessionKey, a);
            ViewBag.CaptchaQuestion = q;
            return View(vm);
        }

        var user = new ApplicationUser
        {
            UserName = vm.Email,
            Email = vm.Email,
            FirstName = vm.FirstName,
            LastName = vm.LastName,
            PhoneNumber = vm.PhoneNumber,
            EmailConfirmed = true
        };

        var createRes = await _userManager.CreateAsync(user, vm.Password);
        if (!createRes.Succeeded)
        {
            foreach (var e in createRes.Errors)
                ModelState.AddModelError(string.Empty, e.Description);
            var (q, a) = GenerateCaptcha();
            HttpContext.Session.SetInt32(RegisterCaptchaSessionKey, a);
            ViewBag.CaptchaQuestion = q;
            return View(vm);
        }

        // Varsayılan rol
        await _userManager.AddToRoleAsync(user, DbSeeder.UserRole);

        await _signInManager.SignInAsync(user, isPersistent: true);
        return RedirectToAction("Index", "Profile");
    }

    private static (string question, int answer) GenerateCaptcha()
    {
        // Basit ve hızlı: 2-9 arası sayılarla + veya -
        var a = Random.Shared.Next(2, 10);
        var b = Random.Shared.Next(2, 10);
        var plus = Random.Shared.Next(0, 2) == 0;
        if (plus)
            return ($"{a} + {b} = ?", a + b);

        // Negatif olmaması için büyükten küçüğü çıkar
        var max = Math.Max(a, b);
        var min = Math.Min(a, b);
        return ($"{max} - {min} = ?", max - min);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
