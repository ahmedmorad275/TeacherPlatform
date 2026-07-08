using TeacherPlatform.Application.DTOs.Students;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Registration;
using TeacherPlatform.Domain.Enums;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class GroupTransferService : IGroupTransferService
    {
        private readonly IUnitOfWork _uow;

        public GroupTransferService(IUnitOfWork unitOfWork)
        {
            _uow = unitOfWork;
        }

        public async Task<int> CreateRequestAsync(int studentId, CreateGroupTransferRequestDto dto)
        {
            var student = await _uow.Students.GetByIdAsync(studentId)
                ?? throw new NotFoundAppException("Student not found.");

            if (student.GroupId == dto.ToGroupId)
                throw new BusinessRuleException("Student in this group already.");

            var existingPendingRequest = await _uow.GroupTransferRequests
                .FirstOrDefaultAsync(r => r.StudentId == studentId && r.Status == RequestStatus.Pending);

            if (existingPendingRequest is not null)
                throw new BusinessRuleException("Request already exist.");

            var request = new GroupTransferRequest
            {
                StudentId = studentId,
                FromGroupId = student.GroupId!.Value,
                ToGroupId = dto.ToGroupId,
                Status = RequestStatus.Pending
            };

            await _uow.GroupTransferRequests.AddAsync(request);
            await _uow.SaveChangesAsync();

            return request.Id;
        }

        public async Task ReviewRequestAsync(int requestId, bool isApproved)
        {
            var request = await _uow.GroupTransferRequests.GetByIdAsync(requestId)
                ?? throw new NotFoundAppException("Request not found.");

            if (request.Status != RequestStatus.Pending)
                throw new BusinessRuleException("Request already reviewed.");

            if (isApproved)
            {
                var student = await _uow.Students.GetByIdAsync(request.StudentId)
                    ?? throw new NotFoundAppException("Student not found.");

                student.GroupId = request.ToGroupId;
                request.Status = RequestStatus.Approved;
            }
            else
            {
                request.Status = RequestStatus.Rejected;
            }

            request.ReviewedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
        }
    }
}