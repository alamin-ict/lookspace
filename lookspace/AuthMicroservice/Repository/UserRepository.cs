using LookspaceMicroservice.Model;

namespace LookspaceMicroservice.Repository
{
    public interface IUserRepository : IGenericRepository<User>
    {

    }
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(UserDbContext context) : base(context)
        {
        }
    }
}
