namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendAsync(string phoneNumber, string title, string body);
    }
}