using TeacherPlatform.Domain.Entities.Registration;

namespace TeacherPlatform.Application.Interfaces.Repositories
{
    public interface IStudentRegistrationRequestRepository : IGenericRepository<StudentRegistrationRequest>
    {
        Task<IReadOnlyList<StudentRegistrationRequest>> GetPendingWithDetailsAsync();
    }
}