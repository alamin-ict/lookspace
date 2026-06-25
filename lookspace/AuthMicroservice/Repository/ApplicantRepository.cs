using LookspaceMicroservice.Model;

namespace LookspaceMicroservice.Repository
{

    public interface IApplicantRepository : IGenericRepository<Applicant>
    {

    }

    public class ApplicantRepository : GenericRepository<Applicant>, IApplicantRepository
    {
        public ApplicantRepository(UserDbContext context)
            : base(context)
        {
        }


    }
}
