using AnketPortali.Data;
using AnketPortali.Models;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Controllers
{
    [Authorize]
    public class QuestionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuestionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AllQuestions()
        {
            var questions = await _context.Questions.Include(q => q.Survey).ToListAsync();
            var modelList = questions.Select(q => new QuestionModel
            {
                Id = q.Id,
                Text = q.Text,
                QuestionType = q.QuestionType,
                SurveyId = q.SurveyId,
                SurveyTitle = q.Survey?.Title
            }).ToList();

            return View(modelList);
        }

        public async Task<IActionResult> Index(int id)
        {
            var questions = await _context.Questions
                                          .Where(q => q.SurveyId == id)
                                          .ToListAsync();

            var modelList = questions.Select(q => new QuestionModel
            {
                Id = q.Id,
                Text = q.Text,
                QuestionType = q.QuestionType,
                SurveyId = q.SurveyId
            }).ToList();

            ViewBag.SurveyId = id;
            return View(modelList);
        }


        public IActionResult Create(int surveyId)
        {
            return View(new QuestionModel { SurveyId = surveyId });
        }

        [HttpPost]
        public async Task<IActionResult> Create(QuestionModel model)
        {
            ModelState.Remove("SurveyTitle");

            if (ModelState.IsValid)
            {
                var question = new Question
                {
                    Text = model.Text,
                    QuestionType = model.QuestionType,
                    SurveyId = model.SurveyId
                };
                _context.Questions.Add(question);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", new { id = model.SurveyId });
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            var model = new QuestionModel
            {
                Id = question.Id,
                Text = question.Text,
                QuestionType = question.QuestionType,
                SurveyId = question.SurveyId
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(QuestionModel model)
        {
            ModelState.Remove("SurveyTitle");

            if (ModelState.IsValid)
            {
                var question = await _context.Questions.FindAsync(model.Id);
                if (question == null) return NotFound();

                question.Text = model.Text;
                question.QuestionType = model.QuestionType;

                _context.Update(question);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", new { id = model.SurveyId });
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question != null)
            {
                int surveyId = question.SurveyId;
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", new { id = surveyId });
            }
            return RedirectToAction("AllQuestions");
        }

        public IActionResult Options(int questionId)
        {
            var question = _context.Questions
                                   .Include(q => q.AnswerOptions)
                                   .FirstOrDefault(q => q.Id == questionId);

            if (question == null) return NotFound();

            return View(question);
        }

        [HttpPost]
        public IActionResult AddOption(int questionId, string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                _context.AnswerOptions.Add(new AnswerOption { QuestionId = questionId, Text = text });
                _context.SaveChanges();
            }
            return RedirectToAction("Options", new { questionId = questionId });
        }

        public IActionResult DeleteOption(int id)
        {
            var option = _context.AnswerOptions.Find(id);
            if (option != null)
            {
                int qId = option.QuestionId;
                _context.AnswerOptions.Remove(option);
                _context.SaveChanges();
                return RedirectToAction("Options", new { questionId = qId });
            }
            return RedirectToAction("AllQuestions");
        }
    }
}