using TeacherPlatform.Application.Interfaces.Repositories;

namespace TeacherPlatform.Application.Interfaces.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        IUserRepository Users { get; }
        IRefreshTokenRepository RefreshTokens { get; }
        IStudentRegistrationRequestRepository StudentRegistrationRequests { get; }
        IGroupTransferRequestRepository GroupTransferRequests { get; }
        IAttendanceRepository Attendances { get; }
        IScheduleRepository Schedules { get; }
        ISessionRepository Sessions { get; }
        IPaymentRepository Payments { get; }

        Task<int> SaveChangesAsync();
        Task<IDisposable> BeginTransactionAsync();
    }
}