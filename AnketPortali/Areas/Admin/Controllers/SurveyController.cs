using AnketPortali.Data;
using Microsoft.EntityFrameworkCore;
using AnketPortali.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class SurveyController : Controller
    {
        private readonly ISurveyRepository _surveyRepo;
        private readonly ApplicationDbContext _context;

        public SurveyController(ISurveyRepository surveyRepo, ApplicationDbContext context)
        {
            _surveyRepo = surveyRepo;
            _context = context;
        }

        // LISTE
        public async Task<IActionResult> Index()
        {
            var surveys = await _surveyRepo.GetAllAsync();
            return View(surveys);
        }

        // OLUSTURMA SAYFASI
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // OLUSTURMA POST
        [HttpPost]
        public async Task<IActionResult> Create(AnketPortali.Models.Survey model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _surveyRepo.AddAsync(model);
            await _surveyRepo.SaveAsync();

            return RedirectToAction("Index");
        }

        // DUZENLEME SAYFASI
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var survey = await _surveyRepo.GetAsync(id);

            if (survey == null)
                return NotFound();

            return View(survey);
        }

        // DUZENLEME POST
        [HttpPost]
        public async Task<IActionResult> Edit(AnketPortali.Models.Survey model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _surveyRepo.Update(model);
            await _surveyRepo.SaveAsync();

            return RedirectToAction("Index");
        }

        // SILME SAYFASI
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var survey = await _surveyRepo.GetAsync(id);

            if (survey == null)
                return NotFound();

            return View(survey);
        }

        // SILME POST
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var survey = await _surveyRepo.GetAsync(id);

            if (survey == null)
                return NotFound();

            _surveyRepo.Remove(survey);
            await _surveyRepo.SaveAsync();

            return RedirectToAction("Index");
        }

        // ANKETE AIT SORU LISTESI
        public async Task<IActionResult> Questions(int id)
        {
            var survey = await _surveyRepo.GetSurveyWithQuestionsAsync(id);

            if (survey == null)
                return NotFound();

            return View(survey);
        }

        // TÜM ANKETLERİN SONUÇ LİSTESİNİ GETİRİR
        [HttpGet]
        public async Task<IActionResult> ResultsList()
        {
            var surveys = await _context.Surveys.ToListAsync();
            return View(surveys);
        }

        // SEÇİLEN ANKETİN DETAYLI SONUÇLARI
        [HttpGet]
        public async Task<IActionResult> Results(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Answers)
                .Include(s => s.Questions)
                    .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null)
                return NotFound();

            return View(survey);
        }
    }
}
