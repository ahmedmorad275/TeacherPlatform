using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Domain.Entities.Academic
{
    public class Group : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public int GradeId { get; set; }
        public Grade Grade { get; set; } = null!;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public int? Capacity { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    }
}
