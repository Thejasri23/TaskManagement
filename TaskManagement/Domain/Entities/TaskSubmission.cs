namespace TaskManagement.Domain.Entities;

public class TaskSubmission
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public int? Score { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsGraded { get; set; } = false;

    public int TaskId { get; set; }
    public TaskItem Task { get; set; } = null!;

    public int StudentId { get; set; }
    public User Student { get; set; } = null!;
}