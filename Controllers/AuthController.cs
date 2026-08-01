using Microsoft.AspNetCore.Mvc;
using PlaylistApp.Models.DTOs;

namespace PlaylistApp.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserSession")))
            {
                return RedirectToAction("Index", "Playlist");
            }

            return View(new LoginDto());
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            if (dto.Username.Equals("akane", StringComparison.OrdinalIgnoreCase) && dto.Password == "123456")
            {
                HttpContext.Session.SetString("UserSession", "Akane");
                return RedirectToAction("Index", "Playlist");
            }

            ModelState.AddModelError("", "Invalid username or password.");
            return View(dto);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
