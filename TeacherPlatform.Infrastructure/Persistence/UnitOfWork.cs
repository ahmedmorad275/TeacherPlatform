using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Infrastructure.Persistence.Repositories;

namespace TeacherPlatform.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork

    {
        private readonly ApplicationDbContext _context;
        private IStudentRepository? _students;
        private IUserRepository? _users;
        private IRefreshTokenRepository? _refreshTokens;
        private IStudentRegistrationRequestRepository? _studentRegistrationRequests;
        private IGroupTransferRequestRepository? _groupTransferRequests;
        private ISessionRepository? _sessions;
        private IScheduleRepository? _schedules;
        private IAttendanceRepository? _attendances;
        private IPaymentRepository? _payments;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IStudentRepository Students => _students ??= new StudentRepository(_context);

        public IUserRepository Users => _users ??= new UserRepository(_context);

        public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);

        public IStudentRegistrationRequestRepository StudentRegistrationRequests => _studentRegistrationRequests ??= new StudentRegistrationRequestRepository(_context);

        public IGroupTransferRequestRepository GroupTransferRequests => _groupTransferRequests ??= new GroupTransferRequestRepository(_context);

        public IAttendanceRepository Attendances => _attendances ??= new AttendanceRepository(_context);

        public IScheduleRepository Schedules => _schedules ??= new ScheduleRepository(_context);

        public ISessionRepository Sessions => _sessions ??= new SessionRepository(_context);

        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<IDisposable> BeginTransactionAsync()
        {
            var transaction = await _context.Database.BeginTransactionAsync();
            return transaction;
        }

        public void Dispose() => _context.Dispose();
    }
}