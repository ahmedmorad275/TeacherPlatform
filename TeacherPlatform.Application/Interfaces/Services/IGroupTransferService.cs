using TeacherPlatform.Application.DTOs.Students;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface IGroupTransferService
    {
        Task<int> CreateRequestAsync(int studentId, CreateGroupTransferRequestDto dto);
        Task ReviewRequestAsync(int requestId, bool isApproved);
    }
}