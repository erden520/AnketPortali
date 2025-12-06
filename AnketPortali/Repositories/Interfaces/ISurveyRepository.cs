using AnketPortali.Models;

namespace AnketPortali.Repositories.Interfaces
{
    public interface ISurveyRepository : IRepository<Survey>
    {
        Task<Survey?> GetSurveyWithQuestionsAsync(int id);
    }
}