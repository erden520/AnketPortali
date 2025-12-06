using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models
{
    public class AnswerOption
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }
        public Question? Question { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Text { get; set; } = null!;

        public int DisplayOrder { get; set; } = 0;
    }
}