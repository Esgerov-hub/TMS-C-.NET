using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Base;
using Domain.Enums;

namespace Domain.Entities
{
    public class SubCategoryEntity : BaseEntity
    {
        public int CategoryId { get; set; }
        public CategoryEntity Category { get; set; }
        public string Name { get; set; }
        public StatusEnum Status { get; set; }
        public ICollection<TaskCategoryEntity> TaskCategories { get; set; } = new List<TaskCategoryEntity>();

    }
}
