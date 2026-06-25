using LookspaceMicroservice.Model;
using Microsoft.EntityFrameworkCore;

namespace LookspaceMicroservice.Repository
{
    
    public interface IJobRepository : IGenericRepository<JobPost>
    {
      
    }

    public class JobRepository : GenericRepository<JobPost>, IJobRepository
    {
        public JobRepository(UserDbContext context)
            : base(context)
        {
        }

       
    }
}
