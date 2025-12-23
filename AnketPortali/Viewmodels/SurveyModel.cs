using System;

namespace AnketPortali.ViewModels
{
    public class SurveyModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public int QuestionCount { get; set; }
    }
}