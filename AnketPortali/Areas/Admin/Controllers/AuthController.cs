using AnketPortali.Data;
using AnketPortali.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AnketPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Username == model.UserName);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı.");
                return View(model);
            }

            // Eğer kullanıcı kilitliyse:
            if (user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
            {
                var kalan = (user.LockoutEnd.Value - DateTime.Now).Minutes;
                ModelState.AddModelError(string.Empty, $"Hesabınız kilitli. {kalan} dakika sonra tekrar deneyin.");
                return View(model);
            }

            // Şifre doğru mu?
            if (user.Password != model.Password)
            {
                user.FailedAttempts++;

                // 3 kez yanlış girerse kilitle
                if (user.FailedAttempts >= 3)
                {
                    user.LockoutEnd = DateTime.Now.AddMinutes(5);
                    user.FailedAttempts = 0; // sayaç sıfırlanır
                }

                await _context.SaveChangesAsync();

                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            // Başarılı giriş → sayaç temizle
            user.FailedAttempts = 0;
            user.LockoutEnd = null;
            await _context.SaveChangesAsync();

            // Cookie oluştur
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Profile()
        {
            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);

            if (user == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                Name = user.Name,
                Username = user.Username
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);

            if (user == null)
                return NotFound();

            user.Name = model.Name;
            user.Username = model.Username;

            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            ViewBag.Message = "Profiliniz güncellendi.";
            return View(model);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);

            if (user == null)
                return NotFound();

            // Mevcut şifre kontrolü
            if (user.Password != model.CurrentPassword)
            {
                ModelState.AddModelError("CurrentPassword", "Mevcut şifre yanlış.");
                return View(model);
            }

            if (model.NewPassword == user.Password)
            {
                ModelState.AddModelError("NewPassword", "Yeni şifre mevcut şifre ile aynı olamaz.");
                return View(model);
            }

            user.Password = model.NewPassword;
            await _context.SaveChangesAsync();

            ViewBag.Message = "Şifreniz başarıyla güncellendi.";
            return View(new ChangePasswordViewModel());
        }
    }
}
