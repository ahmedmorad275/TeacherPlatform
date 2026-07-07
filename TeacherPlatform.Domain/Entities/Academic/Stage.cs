using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Academic
{
    public class Stage : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Grade> Grades { get; set; } = [];
    }
}
