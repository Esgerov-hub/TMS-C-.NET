using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration
{
    public class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
    {
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            builder.Property(p => p.Id)
          .IsRequired();
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Title)
             .IsRequired();

            builder.Property(p => p.Description)
             .HasMaxLength(30)
             .IsRequired();

            builder.Property(p => p.Image)
             .HasMaxLength(512);

            builder.Property(p => p.File)
             .HasMaxLength(512);

            builder.Property(p => p.Type)
                   .IsRequired();
            builder.HasIndex(p => p.Type);

            builder.Property(p => p.TaskStatus)
                   .IsRequired();
            builder.HasIndex(p => p.TaskStatus);

            builder.Property(p => p.Status)
                   .IsRequired();
            builder.HasIndex(p => p.Status);

            builder.Property(p => p.CreatedAt)
                .HasConversion(
                    v => v.AddHours(4),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
                .IsRequired();

            builder.Property(p => p.UpdatedAt)
                .HasConversion(
                    v => v.AddHours(4),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
                .IsRequired();
        }
    }
}
