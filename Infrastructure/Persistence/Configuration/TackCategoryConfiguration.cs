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
    public class TackCategoryConfiguration : IEntityTypeConfiguration<TaskCategoryEntity>
    {
        public void Configure(EntityTypeBuilder<TaskCategoryEntity> builder)
        {
            // Composite key
            builder.HasKey(tc => new { tc.TaskId, tc.CategoryId, tc.SubCategoryId });

            builder.HasOne(tc => tc.Category)
       .WithMany(c => c.TaskCategories)
       .HasForeignKey(tc => tc.CategoryId)
       .OnDelete(DeleteBehavior.Restrict); // NO CASCADE

            builder.HasOne(tc => tc.SubCategory)
                   .WithMany(sc => sc.TaskCategories)
                   .HasForeignKey(tc => tc.SubCategoryId)
                   .OnDelete(DeleteBehavior.Restrict); // NO CASCADE

            builder.HasOne(tc => tc.Task)
                   .WithMany(t => t.TaskCategories)
                   .HasForeignKey(tc => tc.TaskId)
                   .OnDelete(DeleteBehavior.Cascade); // Task silinsə category bağlantıları silinsin

        }
    }
}
