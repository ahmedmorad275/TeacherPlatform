using Microsoft.Extensions.Logging;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.Infrastructure.Notifications
{
    public class StubNotificationService : INotificationService
    {
        private readonly ILogger<StubNotificationService> _logger;

        public StubNotificationService(ILogger<StubNotificationService> logger)
        {
            _logger = logger;
        }

        public Task SendAsync(string phoneNumber, string title, string body)
        {
            _logger.LogInformation("Notification (stub) to {Phone}: {Title} - {Body}", phoneNumber, title, body);
            return Task.CompletedTask;
        }
    }
}