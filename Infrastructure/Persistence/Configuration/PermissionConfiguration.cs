using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration
{
    public class PermissionConfiguration : IEntityTypeConfiguration<PermissionEntity>
    {
        public void Configure(EntityTypeBuilder<PermissionEntity> builder)
        {
            builder.Property(p => p.Id)
           .IsRequired();
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
             .HasMaxLength(30)
             .IsRequired();

            builder.Property(p => p.Status)
                   .IsRequired();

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
