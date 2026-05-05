namespace TaskManagement.Application.DTOs;

public record RegisterDto(string Name, string Email, string Password, string Role);
public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, string Role, string Name);

public record CreateTaskDto(
    string Title,
    string Description,
    string Type,
    DateTime DueDate,
    int StudentId
);

public record TaskResponseDto(
    int Id,
    string Title,
    string Description,
    string Type,
    string Status,
    DateTime DueDate,
    DateTime CreatedAt,
    string StaffName,
    string StudentName
);

public record UpdateTaskStatusDto(string Status);

public record SubmitTaskDto(int TaskId, string Content);

public record GradeSubmissionDto(string? Remarks, int? Score);

public record SubmissionResponseDto(
    int Id,
    int TaskId,
    string TaskTitle,
    string TaskType,
    string Content,
    string? Remarks,
    int? Score,
    bool IsGraded,
    DateTime SubmittedAt,
    string StudentName
);