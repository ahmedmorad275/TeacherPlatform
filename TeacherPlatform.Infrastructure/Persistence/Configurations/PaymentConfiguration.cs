using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeacherPlatform.Domain.Entities.Payments;

namespace TeacherPlatform.Infrastructure.Persistence.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.Property(p => p.Amount).HasColumnType("decimal(10,2)");
            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(p => new { p.StudentId, p.Month, p.Year })
                .IsUnique();

            builder.HasOne(p => p.Student)
                .WithMany()
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.CollectedByUser)
                .WithMany()
                .HasForeignKey(p => p.CollectedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}