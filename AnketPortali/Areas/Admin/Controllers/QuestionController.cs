using AnketPortali.Data;
using AnketPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class QuestionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuestionController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var questions = await _context.Questions
                .Include(q => q.Survey)
                .ToListAsync();

            return View(questions);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int surveyId)
        {
            var survey = await _context.Surveys.FindAsync(surveyId);
            if (survey == null)
                return NotFound();

            var model = new Question
            {
                SurveyId = surveyId
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Question model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                             .SelectMany(v => v.Errors)
                             .Select(e => e.ErrorMessage)
                             .ToList();

                ViewBag.Errors = errors;
                return View(model);
            }

            _context.Questions.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Questions", "Survey", new { id = model.SurveyId });
        }

        [HttpGet]
        public async Task<IActionResult> Options(int id)
        {
            var question = await _context.Questions
                .Include(q => q.AnswerOptions)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound();

            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> AddOption(int questionId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Json(new { success = false, message = "Seçenek metni boş olamaz." });

            var option = new AnswerOption
            {
                QuestionId = questionId,
                Text = text,
                DisplayOrder = 0
            };

            _context.AnswerOptions.Add(option);
            await _context.SaveChangesAsync();

            return Json(new { success = true, id = option.Id, text = option.Text });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOption(int id)
        {
            var option = await _context.AnswerOptions.FindAsync(id);

            if (option == null)
                return Json(new { success = false, message = "Seçenek bulunamadı." });

            _context.AnswerOptions.Remove(option);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
                return NotFound();

            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Question model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Questions.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Questions", "Survey", new { id = model.SurveyId });
        }

        [HttpGet]
        public async Task<IActionResult> EditOption(int id)
        {
            var option = await _context.AnswerOptions.FindAsync(id);

            if (option == null)
                return NotFound();

            return View(option);
        }

        [HttpPost]
        public async Task<IActionResult> EditOption(AnswerOption model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.AnswerOptions.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Options", "Question", new { id = model.QuestionId });
        }
    }
}