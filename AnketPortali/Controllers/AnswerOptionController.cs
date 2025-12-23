using AnketPortali.Models;
using AnketPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortali.Controllers
{
    public class AnswerOptionController : Controller
    {
        private readonly AnswerOptionRepository _optionRepository;

        public AnswerOptionController(AnswerOptionRepository optionRepository)
        {
            _optionRepository = optionRepository;
        }

        [HttpGet]
        public async Task<JsonResult> GetOptions(int questionId)
        {
            var options = _optionRepository.Where(x => x.QuestionId == questionId).ToList();
            return Json(options);
        }

        [HttpPost]
        public async Task<JsonResult> AddOption(int questionId, string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Json(new { success = false, message = "Şık metni boş olamaz" });
            }

            var option = new AnswerOption
            {
                QuestionId = questionId,
                Text = text,
                VoteCount = 0
            };

            await _optionRepository.AddAsync(option);
            return Json(new { success = true, message = "Eklendi" });
        }

        [HttpPost]
        public async Task<JsonResult> DeleteOption(int id)
        {
            await _optionRepository.DeleteAsync(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateOption(int id, string text)
        {
            var option = await _optionRepository.GetByIdAsync(id);
            if (option == null)
            {
                return Json(new { success = false, message = "Şık bulunamadı." });
            }

            option.Text = text;
            await _optionRepository.UpdateAsync(option);

            return Json(new { success = true });
        }
    }
}