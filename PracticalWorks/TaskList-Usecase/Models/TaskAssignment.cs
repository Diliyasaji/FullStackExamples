    public class TaskAssignment
    {
    internal int taskItemId;
    internal int userId;

    public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int TaskItemId { get; set; }
        public TaskItem TaskItem { get; set; }

    }

