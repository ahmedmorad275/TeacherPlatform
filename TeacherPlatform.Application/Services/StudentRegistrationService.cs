using TeacherPlatform.Application.DTOs.Students;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Entities.Registration;
using TeacherPlatform.Domain.Enums;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class StudentRegistrationService : IStudentRegistrationService
    {
        private readonly IUnitOfWork _uow;
        private readonly IPinHasher _hasher;
        private readonly IPinGenerator _pinGenerator;
        private readonly INotificationService _notificationService;

        public StudentRegistrationService(
            IUnitOfWork unitOfWork,
            IPinHasher pinHasher,
            IPinGenerator pinGenerator,
            INotificationService notificationService)
        {
            _uow = unitOfWork;
            _hasher = pinHasher;
            _pinGenerator = pinGenerator;
            _notificationService = notificationService;
        }

        public async Task<int> CreateRequestAsync(CreateRegistrationRequestDto dto)
        {
            var existingRequest = await _uow.StudentRegistrationRequests
                .FirstOrDefaultAsync(r => r.PhoneNumber == dto.PhoneNumber && r.Status == RequestStatus.Pending);

            if (existingRequest is not null)
                throw new BusinessRuleException("Request with this phone number waiting for review.");

            var existingUser = await _uow.Users.FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);
            if (existingUser is not null)
                throw new BusinessRuleException("Phone number already registered.");

            var request = new StudentRegistrationRequest
            {
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                ParentPhoneNumber = dto.ParentPhoneNumber,
                StageId = dto.StageId,
                GradeId = dto.GradeId,
                BranchId = dto.BranchId,
                GroupId = dto.GroupId,
                Status = RequestStatus.Pending
            };

            await _uow.StudentRegistrationRequests.AddAsync(request);
            await _uow.SaveChangesAsync();

            return request.Id;
        }

        public async Task<IReadOnlyList<RegistrationRequestDto>> GetPendingRequestsAsync()
        {
            var requests = await _uow.StudentRegistrationRequests.GetPendingWithDetailsAsync();

            return requests.Select(r => new RegistrationRequestDto
            {
                Id = r.Id,
                FullName = r.FullName,
                PhoneNumber = r.PhoneNumber,
                ParentPhoneNumber = r.ParentPhoneNumber,
                StageName = r.Stage.Name,
                GradeName = r.Grade.Name,
                BranchName = r.Branch.Name,
                GroupName = r.Group.Name,
                Status = r.Status,
                RejectionReason = r.RejectionReason,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        public async Task ReviewRequestAsync(int requestId, ReviewRegistrationRequestDto dto)
        {
            var request = await _uow.StudentRegistrationRequests.GetByIdAsync(requestId)
                ?? throw new NotFoundAppException("Request not found.");

            if (request.Status != RequestStatus.Pending)
                throw new BusinessRuleException("Request already reviewed.");

            if (!dto.IsApproved)
            {
                request.Status = RequestStatus.Rejected;
                request.RejectionReason = dto.RejectionReason;
                request.ReviewedAt = DateTime.UtcNow;

                await _uow.SaveChangesAsync();

                await _notificationService.SendAsync(
                    phoneNumber: request.PhoneNumber,
                    title: "تم رفض طلب التسجيل",
                    body: $"نأسف، تم رفض طلب تسجيلك. السبب: {dto.RejectionReason}");

                return;
            }

            using var transaction = await _uow.BeginTransactionAsync();
            try
            {
                var generatedPin = _pinGenerator.Generate();

                var user = new User
                {
                    PhoneNumber = request.PhoneNumber,
                    PinHash = _hasher.Hash(generatedPin),
                    Role = UserRole.Student,
                    IsActive = true
                };

                await _uow.Users.AddAsync(user);
                await _uow.SaveChangesAsync();

                var student = new Student
                {
                    UserId = user.Id,
                    FullName = request.FullName,
                    ParentPhoneNumber = request.ParentPhoneNumber,
                    StageId = request.StageId,
                    GradeId = request.GradeId,
                    BranchId = request.BranchId,
                    GroupId = request.GroupId
                };

                await _uow.Students.AddAsync(student);

                request.Status = RequestStatus.Approved;
                request.ReviewedAt = DateTime.UtcNow;

                await _uow.SaveChangesAsync();
                await transaction.CommitAsync();

                await _notificationService.SendAsync(
                    phoneNumber: request.PhoneNumber,
                    title: "تم قبول طلب التسجيل",
                    body: $"تم قبولك بنجاح. رقم الدخول: {request.PhoneNumber} - كود الدخول: {generatedPin}");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> CreateStudentManuallyAsync(CreateStudentManuallyDto dto)
        {
            var existingUser = await _uow.Users.FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);
            if (existingUser is not null)
                throw new BusinessRuleException("Phone number already registered.");

            using var transaction = await _uow.BeginTransactionAsync();
            try
            {
                var generatedPin = _pinGenerator.Generate();

                var user = new User
                {
                    PhoneNumber = dto.PhoneNumber,
                    PinHash = _hasher.Hash(generatedPin),
                    Role = UserRole.Student,
                    IsActive = true
                };

                await _uow.Users.AddAsync(user);
                await _uow.SaveChangesAsync();

                var student = new Student
                {
                    UserId = user.Id,
                    FullName = dto.FullName,
                    ParentPhoneNumber = dto.ParentPhoneNumber,
                    StageId = dto.StageId,
                    GradeId = dto.GradeId,
                    BranchId = dto.BranchId,
                    GroupId = dto.GroupId
                };

                await _uow.Students.AddAsync(student);
                await _uow.SaveChangesAsync();
                await transaction.CommitAsync();

                await _notificationService.SendAsync(
                    phoneNumber: dto.PhoneNumber,
                    title: "تم إنشاء حسابك",
                    body: $"رقم الدخول: {dto.PhoneNumber} - كود الدخول: {generatedPin}");

                return student.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}