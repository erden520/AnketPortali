using AnketPortali.Models;
using System.ComponentModel.DataAnnotations;

namespace AnketPortali.ViewModels
{
    public class QuestionModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Soru metni boş bırakılamaz.")]
        [Display(Name = "Soru Metni")]
        public string Text { get; set; }

        public int SurveyId { get; set; }

        [Display(Name = "Soru Tipi")]
        public QuestionType QuestionType { get; set; } = QuestionType.Text;

        public string SurveyTitle { get; set; }
    }
}