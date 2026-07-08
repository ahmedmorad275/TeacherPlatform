using TeacherPlatform.Application.DTOs.Students;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface IStudentRegistrationService
    {
        Task<int> CreateRequestAsync(CreateRegistrationRequestDto dto);
        Task<IReadOnlyList<RegistrationRequestDto>> GetPendingRequestsAsync();
        Task ReviewRequestAsync(int requestId, ReviewRegistrationRequestDto dto);
        Task<int> CreateStudentManuallyAsync(CreateStudentManuallyDto dto);
    }
}