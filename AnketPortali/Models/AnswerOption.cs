using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnketPortali.Models
{
    public class AnswerOption
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = "";

        public int VoteCount { get; set; } = 0;

        public int QuestionId { get; set; }
        public Question? Question { get; set; }
    }
}