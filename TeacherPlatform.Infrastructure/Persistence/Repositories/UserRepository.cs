using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
