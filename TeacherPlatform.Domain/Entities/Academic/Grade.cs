using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Academic
{
    public class Grade : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int StageId { get; set; }
        public Stage Stage { get; set; } = null!;

        public ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}
