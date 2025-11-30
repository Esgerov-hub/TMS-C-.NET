namespace Domain.Entities
{
    public class UserTaskEntity
    {
        public int TaskId { get; set; }
        public TaskEntity Task { get; set; }
        public int UserId { get; set; }
        public UserEntity User { get; set; }

        public ICollection<UserEntity> Users { get; set; }
        public ICollection<TaskEntity> Tasks { get; set; }
    }
}
