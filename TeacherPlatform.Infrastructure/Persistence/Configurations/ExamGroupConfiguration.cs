using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeacherPlatform.Domain.Entities.Exams;

namespace TeacherPlatform.Infrastructure.Persistence.Configurations
{
    public class ExamGroupConfiguration : IEntityTypeConfiguration<ExamGroup>
    {
        public void Configure(EntityTypeBuilder<ExamGroup> builder)
        {
            builder.ToTable("ExamGroups");

            builder.HasKey(eg => new { eg.ExamId, eg.GroupId });

            builder.HasOne(eg => eg.Exam)
                .WithMany(e => e.ExamGroups)
                .HasForeignKey(eg => eg.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(eg => eg.Group)
                .WithMany()
                .HasForeignKey(eg => eg.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}