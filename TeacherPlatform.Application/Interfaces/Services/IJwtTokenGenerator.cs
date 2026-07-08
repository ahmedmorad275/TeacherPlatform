using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
    }
}
