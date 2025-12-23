using AnketPortali.Data;
using AnketPortali.Models;
using AnketPortali.Repositories;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly SurveyRepository _surveyRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly ApplicationDbContext _context;

        public HomeController(UserManager<AppUser> userManager,
                              SignInManager<AppUser> signInManager,
                              SurveyRepository surveyRepository,
                              QuestionRepository questionRepository,
                              ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _surveyRepository = surveyRepository;
            _questionRepository = questionRepository;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (!_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Login");
            }

            ViewBag.ActiveSurveys = (await _surveyRepository.Where(x => x.IsActive).ToListAsync()).Count();

            if (User.IsInRole("Admin"))
            {
                ViewBag.TotalSurveys = (await _surveyRepository.GetAllAsync()).Count();
                ViewBag.TotalQuestions = (await _questionRepository.GetAllAsync()).Count();
                ViewBag.TotalUsers = _userManager.Users.Count();

                var latestSurveys = await _context.Surveys
                    .Include(s => s.Questions)
                    .OrderByDescending(s => s.CreatedAt)
                    .Take(5)
                    .ToListAsync();
                return View(latestSurveys);
            }
            else
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var participatedCount = await _context.Answers
                        .Where(a => a.UserId == user.Id)
                        .Select(a => a.Question.SurveyId)
                        .Distinct()
                        .CountAsync();
                    ViewBag.ParticipatedSurveys = participatedCount;
                }

                return View(new List<Survey>());
            }
        }

        [AllowAnonymous]
        public IActionResult Login() { return View(); }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError("", "Kullanýcý bulunamadý!");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Çok fazla hatalý giriþ yaptýnýz! Hesabýnýz kilitlendi.");
                return View(model);
            }

            ModelState.AddModelError("", "Hatalý giriþ!");
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Register() { return View(); }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = new AppUser { UserName = model.UserName, Email = model.Email, FullName = model.FullName };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Uye");
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var model = new UserUpdateModel
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(UserUpdateModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");


            model.UserName = user.UserName;

            if (!ModelState.IsValid) return View(model);

            user.FullName = model.FullName;
            user.Email = model.Email;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach (var item in updateResult.Errors)
                    ModelState.AddModelError("", item.Description);
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                if (string.IsNullOrEmpty(model.CurrentPassword))
                {
                    ModelState.AddModelError("", "Þifre deðiþtirmek için mevcut þifrenizi girmelisiniz!");
                    return View(model);
                }

                var passwordResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

                if (!passwordResult.Succeeded)
                {
                    foreach (var item in passwordResult.Errors)
                        ModelState.AddModelError("", item.Description);
                    return View(model);
                }
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["Message"] = "Bilgileriniz baþarýyla güncellendi!";
            return View(model);
        }

        public IActionResult UserList()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            await _userManager.AddToRoleAsync(user, newRole);

            TempData["Message"] = $"{user.UserName} kullanýcýsýnýn yetkisi '{newRole}' olarak deðiþtirildi.";
            return RedirectToAction("UserList");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (user.Id == currentUser.Id)
            {
                TempData["Message"] = "Hata: Kendi hesabýnýzý silemezsiniz!";
                return RedirectToAction("UserList");
            }

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["Message"] = $"{user.UserName} kullanýcýsý baþarýyla silindi.";
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return RedirectToAction("UserList");
        }
    }
}