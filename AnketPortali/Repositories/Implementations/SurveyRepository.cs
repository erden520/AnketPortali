using AnketPortali.Data;
using AnketPortali.Models;
using AnketPortali.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Repositories.Implementations
{
    public class SurveyRepository : Repository<Survey>, ISurveyRepository
    {
        private readonly ApplicationDbContext _context;

        public SurveyRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Survey?> GetSurveyWithQuestionsAsync(int id)
        {
            return await _context.Surveys
                .Include(s => s.Questions)
                .ThenInclude(q => q.AnswerOptions)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}