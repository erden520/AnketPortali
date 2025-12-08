using AnketPortali.Data;
using AnketPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Controllers
{
    public class SurveyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SurveyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Öğrenciye gösterilecek aktif anket listesi
        public async Task<IActionResult> Index()
        {
            var surveys = await _context.Surveys
                .Where(s => s.IsActive)
                .ToListAsync();

            return View(surveys);
        }

        // GET: Anket doldurma ekranı
        [HttpGet]
        public async Task<IActionResult> Fill(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                    .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null)
                return NotFound();

            return View(survey);
        }

        // POST: Cevapları kaydetme
        [HttpPost]
        public async Task<IActionResult> FillPost(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                    .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null)
                return NotFound();

            foreach (var q in survey.Questions)
            {
                string inputName = "answer_" + q.Id;

                if (q.QuestionType == QuestionType.Text)
                {
                    var value = Request.Form[inputName];

                    _context.Answers.Add(new Answer
                    {
                        SurveyId = id,
                        QuestionId = q.Id,
                        TextAnswer = value
                    });
                }
                else if (q.QuestionType == QuestionType.SingleChoice)
                {
                    var value = Request.Form[inputName];

                    if (!string.IsNullOrEmpty(value))
                    {
                        _context.Answers.Add(new Answer
                        {
                            SurveyId = id,
                            QuestionId = q.Id,
                            OptionId = int.Parse(value)
                        });
                    }
                }
                else if (q.QuestionType == QuestionType.MultipleChoice)
                {
                    var values = Request.Form[inputName];

                    foreach (var v in values)
                    {
                        _context.Answers.Add(new Answer
                        {
                            SurveyId = id,
                            QuestionId = q.Id,
                            OptionId = int.Parse(v)
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Thanks");
        }

        public IActionResult Thanks()
        {
            return View();
        }
    }
}