using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}

public interface ITaskService
{
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, int staffId);
    Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync();
    Task<IEnumerable<TaskResponseDto>> GetTasksByStudentAsync(int studentId);
    Task<IEnumerable<TaskResponseDto>> GetTasksByStaffAsync(int staffId);
    Task<TaskResponseDto?> GetTaskByIdAsync(int taskId);
    Task<bool> UpdateTaskStatusAsync(int taskId, string status, int staffId);
    Task<bool> DeleteTaskAsync(int taskId, int staffId);
}

public interface ISubmissionService
{
    Task<SubmissionResponseDto?> SubmitTaskAsync(SubmitTaskDto dto, int studentId);
    Task<IEnumerable<SubmissionResponseDto>> GetSubmissionsByTaskAsync(int taskId);
    Task<IEnumerable<SubmissionResponseDto>> GetMySubmissionsAsync(int studentId);
    Task<bool> GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto, int staffId);
}