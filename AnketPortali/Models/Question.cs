using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models
{
    public class Question
    {
        public int Id { get; set; }

        public int SurveyId { get; set; }
        public Survey? Survey { get; set; } = null!;

        [Required, MaxLength(500)]
        public string Text { get; set; } = null!;

        public QuestionType QuestionType { get; set; } = QuestionType.Text;

        public ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();

        public List<Answer>? Answers { get; set; }
    }
}