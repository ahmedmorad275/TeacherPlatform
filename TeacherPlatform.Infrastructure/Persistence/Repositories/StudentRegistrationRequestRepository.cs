using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Registration;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class StudentRegistrationRequestRepository
        : GenericRepository<StudentRegistrationRequest>, IStudentRegistrationRequestRepository
    {
        public StudentRegistrationRequestRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IReadOnlyList<StudentRegistrationRequest>> GetPendingWithDetailsAsync()
            => await _context.StudentRegistrationRequests
                .Where(r => r.Status == RequestStatus.Pending)
                .Include(r => r.Stage)
                .Include(r => r.Grade)
                .Include(r => r.Branch)
                .Include(r => r.Group)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
    }
}