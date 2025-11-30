using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Base;

namespace Domain.Entities
{
    public class TaskCategoryEntity
    {
        public int CategoryId { get; set; }
        public CategoryEntity Category { get; set; }
        public int SubCategoryId { get; set; }
        public SubCategoryEntity SubCategory { get; set; }
        public int TaskId { get; set; }
        public TaskEntity Task { get; set; }
        public ICollection<TaskEntity> Tasks { get; set; }
    }

}
