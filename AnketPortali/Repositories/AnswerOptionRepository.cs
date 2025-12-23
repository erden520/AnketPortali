using AnketPortali.Models;
using AnketPortali.Data;

namespace AnketPortali.Repositories
{
    public class AnswerOptionRepository : GenericRepository<AnswerOption>
    {
        public AnswerOptionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}