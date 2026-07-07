using TeacherPlatform.Application.Interfaces.Repositories;

namespace TeacherPlatform.Application.Interfaces.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }

        Task<int> SaveChangesAsync();
        Task<IDisposable> BeginTransactionAsync();
    }
}