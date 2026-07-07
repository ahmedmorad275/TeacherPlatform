using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Entities.Exams;
using TeacherPlatform.Domain.Entities.Files;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Entities.Messaging;
using TeacherPlatform.Domain.Entities.Notifications;
using TeacherPlatform.Domain.Entities.Payments;
using TeacherPlatform.Domain.Entities.Registration;
using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        //Identity
        public DbSet<User> Users => Set<User>();
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Assistant> Assistants => Set<Assistant>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        // Academic
        public DbSet<Stage> Stages => Set<Stage>();
        public DbSet<Grade> Grades => Set<Grade>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Group> Groups => Set<Group>();

        // Registration
        public DbSet<StudentRegistrationRequest> StudentRegistrationRequests => Set<StudentRegistrationRequest>();
        public DbSet<GroupTransferRequest> GroupTransferRequests => Set<GroupTransferRequest>();

        // Scheduling
        public DbSet<Schedule> Schedules => Set<Schedule>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Attendance> Attendances => Set<Attendance>();

        // Payments
        public DbSet<Payment> Payments => Set<Payment>();

        // Exams
        public DbSet<Exam> Exams => Set<Exam>();
        public DbSet<ExamGroup> ExamGroups => Set<ExamGroup>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
        public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
        public DbSet<ExamAttempt> ExamAttempts => Set<ExamAttempt>();
        public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();

        // Messaging
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();

        // Notifications
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Announcement> Announcements => Set<Announcement>();

        // Files
        public DbSet<FileEntity> Files => Set<FileEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditInfo();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditInfo()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is AuditableEntity &&
                            (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (AuditableEntity)entry.Entity;
                if (entry.State == EntityState.Added)
                    entity.CreatedAt = DateTime.UtcNow;
                else
                    entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
