namespace task.Models
{

    public enum StatusEnum
    {
        ACTIVE = 0,
        COMPLETED = 1

    }
    public class UserTask
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public StatusEnum Status { get; set; }
    }
}
