namespace TaskManagement.Domain.Entities;

public enum TaskType { Write, Submit, Quiz }
public enum TaskStatus { Pending, InProgress, Completed, Overdue }

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskType Type { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Pending;
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int StaffId { get; set; }
    public User Staff { get; set; } = null!;

    public int StudentId { get; set; }
    public User Student { get; set; } = null!;

    public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
}
