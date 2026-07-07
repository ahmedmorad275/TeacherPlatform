using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeacherPlatform.Domain.Entities.Exams;

namespace TeacherPlatform.Infrastructure.Persistence.Configurations
{
    public class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
    {
        public void Configure(EntityTypeBuilder<ExamAttempt> builder)
        {
            builder.ToTable("ExamAttempts");

            builder.Property(ea => ea.Score).HasColumnType("decimal(6,2)");
            builder.Property(ea => ea.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(ea => new { ea.StudentId, ea.ExamId })
                .IsUnique();

            builder.HasOne(ea => ea.Student)
                .WithMany()
                .HasForeignKey(ea => ea.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ea => ea.Exam)
                .WithMany(e => e.ExamAttempts)
                .HasForeignKey(ea => ea.ExamId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}