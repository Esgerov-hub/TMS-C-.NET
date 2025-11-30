using Domain.Base;
using Domain.Enums;

namespace Domain.Entities
{
    public class TaskEntity : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public string? File { get; set; }
        public TaskTypeEnum Type { get; set; }
        public TaskStatusEnum TaskStatus { get; set; }
        public StatusEnum Status { get; set; }
        public ICollection<TaskCategoryEntity> TaskCategories { get; set; } = new List<TaskCategoryEntity>();
        public ICollection<UserTaskEntity> UserTasks { get; set; } = new List<UserTaskEntity>();

    }
}
