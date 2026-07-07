using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Academic
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}
