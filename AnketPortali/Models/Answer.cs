namespace AnketPortali.Models
{
    public class Answer
    {
        public int Id { get; set; }

        public int SurveyId { get; set; }
        public int QuestionId { get; set; }

        public string? TextAnswer { get; set; }
        public int? OptionId { get; set; }
    }
}