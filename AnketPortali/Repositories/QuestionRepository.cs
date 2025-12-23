using AnketPortali.Models;
using AnketPortali.Data;

namespace AnketPortali.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}