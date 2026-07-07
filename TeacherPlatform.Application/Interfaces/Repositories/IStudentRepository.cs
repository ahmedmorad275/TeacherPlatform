using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Application.Interfaces.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student?> GetByPhoneNumberAsync(string phoneNumber);
        Task<Student?> GetWithFullDetailsAsync(int studentId);
        Task<IReadOnlyList<Student>> GetByGroupIdAsync(int groupId);
    }
}