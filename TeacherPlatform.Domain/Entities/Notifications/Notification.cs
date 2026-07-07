using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Notifications
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string Title { get; set; } = default!;
        public string Body { get; set; } = default!;
        public NotificationChannel Channel { get; set; } = NotificationChannel.WhatsApp;
        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
        public DateTime? SentAt { get; set; }
    }
}