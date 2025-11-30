using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration
{
    public class UserTaskConfiguration : IEntityTypeConfiguration<UserTaskEntity>
    {
        public void Configure(EntityTypeBuilder<UserTaskEntity> builder)
        {
            // Composite key
            builder.HasKey(ur => new { ur.UserId, ur.TaskId });

            // Relations
            builder.HasOne(ur => ur.User)
                   .WithMany(u => u.UserTasks)
                   .HasForeignKey(ur => ur.UserId);

            builder.HasOne(ur => ur.Task)
                   .WithMany(r => r.UserTasks)
                   .HasForeignKey(ur => ur.TaskId);
        }
    }
}
