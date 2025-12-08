using AnketPortali.Data;
using AnketPortali.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class AdminUserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminUserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var users = await _context.AdminUsers.ToListAsync();
            return View(users);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> Create(AdminUser model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.AdminUsers.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.AdminUsers.FindAsync(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // EDIT (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(AdminUser model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.AdminUsers.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.AdminUsers.FindAsync(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // DELETE (POST)
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.AdminUsers.FindAsync(id);

            if (user == null)
                return NotFound();

            _context.AdminUsers.Remove(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // CHANGE PASSWORD (GET)
        public async Task<IActionResult> ChangePassword(int id)
        {
            var user = await _context.AdminUsers.FindAsync(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // CHANGE PASSWORD (POST)
        [HttpPost]
        public async Task<IActionResult> ChangePassword(int id, string newPassword)
        {
            var user = await _context.AdminUsers.FindAsync(id);

            if (user == null)
                return NotFound();

            user.Password = newPassword;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}