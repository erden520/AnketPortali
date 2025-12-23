using AnketPortali.Models;
using AnketPortali.Data;

namespace AnketPortali.Repositories
{
    public class SurveyRepository : GenericRepository<Survey>
    {
        public SurveyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}