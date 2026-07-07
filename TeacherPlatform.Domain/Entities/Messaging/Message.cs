using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Domain.Entities.Messaging
{
    public class Message : BaseEntity
    {
        public int ConversationId { get; set; }
        public Conversation Conversation { get; set; } = null!;

        public int SenderId { get; set; }
        public User Sender { get; set; } = null!;

        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }
    }
}