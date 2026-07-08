using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Registration;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class GroupTransferRequestRepository : GenericRepository<GroupTransferRequest>, IGroupTransferRequestRepository
    {
        public GroupTransferRequestRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
