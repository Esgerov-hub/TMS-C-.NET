using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.Property(p => p.Id)
             .IsRequired();
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Username)
             .HasMaxLength(30)
             .IsRequired();

            builder.Property(p => p.Name)
             .HasMaxLength(30)
             .IsRequired();

            builder.Property(p => p.Surname)
             .HasMaxLength(30)
             .IsRequired();

            builder.Property(p => p.Email)
             .IsRequired();

            builder.Property(p => p.Phone)
             .HasMaxLength(20)
             .IsRequired();

            builder.Property(p => p.PasswordHash)
             .IsRequired();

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

            // UserEntity -> UserTaskEntity (one-to-many)
            builder.HasMany(u => u.UserTasks)
                   .WithOne(ut => ut.User)       // UserTaskEntity-də User navigation property olmalıdır
                   .HasForeignKey(ut => ut.UserId);

        }
    }
}
