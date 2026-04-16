using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Giriþ Yap'a basýnca buraya gelecek: Admin mi Kullanýcý mý?
        public IActionResult LoginSelection()
        {
            // Bu sayfayý henüz tasarlamadýk ama linki çalýþsýn diye ekliyoruz.
            // Ýstersen direkt Login sayfasýna yönlendirip orada tab (sekme) ile de ayýrabiliriz.
            // Þimdilik Login sayfasýna atalým.
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            // Kayýt ol sayfasý (Henüz yapmadýk ama linki hazýr olsun)
            return View();
        }
    }
}
