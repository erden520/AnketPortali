using Microsoft.AspNetCore.SignalR;
using AnketPortali.Hubs;
using AutoMapper;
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
    public class SurveyController : Controller
    {
        private readonly SurveyRepository _surveyRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IHubContext<SurveyHub> _hubContext;

        public SurveyController(SurveyRepository surveyRepository,
                              QuestionRepository questionRepository,
                              ApplicationDbContext context,
                              UserManager<AppUser> userManager,
                              IMapper mapper,
                              IHubContext<SurveyHub> hubContext)
        {
            _surveyRepository = surveyRepository;
            _questionRepository = questionRepository;
            _context = context;
            _userManager = userManager;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        // --- GÜNCELLENEN KISIM: Sadece Aktifler ---
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var participatedSurveyIds = new List<int>();

            if (user != null)
            {
                // Kullanıcının katıldığı anketleri bul (Buton kontrolü için lazım)
                participatedSurveyIds = await _context.Answers
                    .Where(a => a.UserId == user.Id)
                    .Select(a => a.Question.SurveyId)
                    .Distinct()
                    .ToListAsync();

                ViewBag.ParticipatedSurveyIds = participatedSurveyIds;
            }

            IQueryable<Survey> query = _context.Surveys.Include(x => x.Questions);

            // FİLTRELEME: Eğer kullanıcı Admin DEĞİLSE...
            if (!User.IsInRole("Admin"))
            {
                // KURAL: Sadece ve Sadece AKTİF olanları getir.
                // Katılmış olsa bile pasifse burada görmesin (MyHistory'de görecek).
                query = query.Where(x => x.IsActive);
            }

            var list = await query.OrderByDescending(x => x.CreatedAt).ToListAsync();

            var model = list.Select(x => new SurveyModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                QuestionCount = x.Questions.Count
            }).ToList();

            return View(model);
        }
        // ---------------------------------------------

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(SurveyModel model)
        {
            if (ModelState.IsValid)
            {
                var survey = _mapper.Map<Survey>(model);
                survey.CreatedAt = DateTime.Now;
                survey.IsActive = true;

                await _surveyRepository.AddAsync(survey);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var survey = await _surveyRepository.GetByIdAsync(id);
            if (survey == null) return NotFound();

            var model = _mapper.Map<SurveyModel>(survey);
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(SurveyModel model)
        {
            if (ModelState.IsValid)
            {
                var survey = await _surveyRepository.GetByIdAsync(model.Id);
                if (survey == null) return NotFound();

                survey.Title = model.Title;
                survey.Description = model.Description;

                await _surveyRepository.UpdateAsync(survey);

                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _surveyRepository.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var survey = await _surveyRepository.GetByIdAsync(id);
            if (survey != null)
            {
                survey.IsActive = !survey.IsActive;
                await _surveyRepository.UpdateAsync(survey);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Fill(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                bool hasAnswered = await _context.Answers
                    .AnyAsync(a => a.UserId == user.Id && a.Question.SurveyId == id);

                if (hasAnswered)
                {
                    TempData["Message"] = "Bu ankete daha önce katıldınız, tekrar dolduramazsınız.";
                    return RedirectToAction("Index");
                }
            }

            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();

            if (!survey.IsActive)
            {
                TempData["Message"] = "Bu anket şu anda aktif değil.";
                return RedirectToAction("Index", "Home");
            }

            return View(survey);
        }

        [HttpPost]
        public async Task<IActionResult> FillPost(int id, IFormCollection form)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            bool hasAnswered = await _context.Answers.AnyAsync(a => a.UserId == user.Id && a.Question.SurveyId == id);
            if (hasAnswered) return RedirectToAction("Index");

            foreach (var key in form.Keys)
            {
                if (key.StartsWith("answer_"))
                {
                    if (int.TryParse(key.Replace("answer_", ""), out int questionId))
                    {
                        var question = await _questionRepository.GetByIdAsync(questionId);
                        if (question == null) continue;

                        var submittedValues = form[key];

                        foreach (var val in submittedValues)
                        {
                            if (string.IsNullOrEmpty(val)) continue;

                            var answer = new Answer
                            {
                                QuestionId = questionId,
                                UserId = user.Id
                            };

                            if (question.QuestionType == QuestionType.Text)
                            {
                                answer.Text = val;
                            }
                            else if (question.QuestionType == QuestionType.MultipleChoice ||
                                     question.QuestionType == QuestionType.Checkbox)
                            {
                                if (int.TryParse(val, out int optionId))
                                {
                                    answer.AnswerOptionId = optionId;
                                }
                            }
                            else if (question.QuestionType == QuestionType.YesNo)
                            {
                                answer.Text = val;
                            }

                            _context.Answers.Add(answer);
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveSurveyUpdate");

            TempData["Message"] = "Anket başarıyla gönderildi!";
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Results(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                    .ThenInclude(q => q.AnswerOptions)
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Answers)
                    .ThenInclude(a => a.User)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (survey == null) return NotFound();

            return View(survey);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reports()
        {
            var surveys = await _context.Surveys
                .Include(s => s.Questions)
                .ThenInclude(q => q.Answers)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return View(surveys);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DownloadResults(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .ThenInclude(q => q.Answers)
                .ThenInclude(a => a.User)
                .Include(s => s.Questions)
                .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (survey == null) return NotFound();

            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Anket Basligi;Soru;Cevap Veren;Verilen Cevap;Tarih");

            foreach (var q in survey.Questions)
            {
                foreach (var ans in q.Answers)
                {
                    var cevapMetni = "";
                    if (q.QuestionType == QuestionType.Text || q.QuestionType == QuestionType.YesNo)
                    {
                        cevapMetni = ans.Text;
                    }
                    else if (ans.AnswerOptionId != null)
                    {
                        var option = q.AnswerOptions.FirstOrDefault(x => x.Id == ans.AnswerOptionId);
                        cevapMetni = option?.Text ?? "Bilinmiyor";
                    }

                    builder.AppendLine($"{survey.Title};{q.Text};{ans.User?.UserName ?? "Anonim"};{cevapMetni};{DateTime.Now.ToShortDateString()}");
                }
            }

            var fileName = $"AnketSonuc_{survey.Title}_{DateTime.Now:yyyyMMdd}.csv";
            return File(System.Text.Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", fileName);
        }

        [Authorize]
        public async Task<IActionResult> MyAnswers(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            // Anketi, Soruları, Şıkları ve Cevapları getir
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .ThenInclude(q => q.AnswerOptions)
                .Include(s => s.Questions)
                .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();

            // Kritik Nokta: Soruların içindeki cevap listesinden, 
            // sadece BU kullanıcının verdiklerini bırak, diğerlerini filtrele.
            foreach (var q in survey.Questions)
            {
                q.Answers = q.Answers.Where(a => a.UserId == user.Id).ToList();
            }

            return View(survey);
        }

        [Authorize]
        public async Task<IActionResult> MyHistory()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            // Katıldığım anket ID'lerini bul
            var participatedSurveyIds = await _context.Answers
                .Where(a => a.UserId == user.Id)
                .Select(a => a.Question.SurveyId)
                .Distinct()
                .ToListAsync();

            // Sadece bu ID'lere sahip anketleri getir.
            // BURADA IsActive KONTROLÜ YOK -> Yani Pasifler de görünür (Doğru Mantık)
            var mySurveys = await _context.Surveys
                .Where(s => participatedSurveyIds.Contains(s.Id))
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return View(mySurveys);
        }
    }
}