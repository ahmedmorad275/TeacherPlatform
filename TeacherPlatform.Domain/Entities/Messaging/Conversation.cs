using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Identity;

namespace TeacherPlatform.Domain.Entities.Messaging
{
    public class Conversation : AuditableEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int StaffUserId { get; set; }
        public User StaffUser { get; set; } = null!;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}