using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

using TaskStatus = TaskManagement.Domain.Entities.TaskStatus;
namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    public TaskService(AppDbContext db) => _db = db;

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, int staffId)
    {
        if (!Enum.TryParse<TaskType>(dto.Type, true, out var taskType))
            throw new ArgumentException($"Invalid task type '{dto.Type}'. Use Write, Submit, or Quiz.");

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Type = taskType,
            DueDate = dto.DueDate,
            StaffId = staffId,
            StudentId = dto.StudentId
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Staff).LoadAsync();
        await _db.Entry(task).Reference(t => t.Student).LoadAsync();

        return MapTask(task);
    }

    public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
    {
        var tasks = await _db.Tasks
            .Include(t => t.Staff).Include(t => t.Student)
            .OrderByDescending(t => t.CreatedAt).ToListAsync();
        return tasks.Select(MapTask);
    }

    public async Task<IEnumerable<TaskResponseDto>> GetTasksByStudentAsync(int studentId)
    {
        var tasks = await _db.Tasks
            .Include(t => t.Staff).Include(t => t.Student)
            .Where(t => t.StudentId == studentId)
            .OrderByDescending(t => t.CreatedAt).ToListAsync();
        return tasks.Select(MapTask);
    }

    public async Task<IEnumerable<TaskResponseDto>> GetTasksByStaffAsync(int staffId)
    {
        var tasks = await _db.Tasks
            .Include(t => t.Staff).Include(t => t.Student)
            .Where(t => t.StaffId == staffId)
            .OrderByDescending(t => t.CreatedAt).ToListAsync();
        return tasks.Select(MapTask);
    }

    public async Task<TaskResponseDto?> GetTaskByIdAsync(int taskId)
    {
        var task = await _db.Tasks
            .Include(t => t.Staff).Include(t => t.Student)
            .FirstOrDefaultAsync(t => t.Id == taskId);
        return task == null ? null : MapTask(task);
    }

    public async Task<bool> UpdateTaskStatusAsync(int taskId, string status, int staffId)
    {
        // ✅ FIXED HERE
        if (!Enum.TryParse<TaskStatus>(status, true, out var taskStatus)) return false;

        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.StaffId == staffId);
        if (task == null) return false;

        task.Status = taskStatus;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTaskAsync(int taskId, int staffId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.StaffId == staffId);
        if (task == null) return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }

    private static TaskResponseDto MapTask(TaskItem t) => new(
        t.Id, t.Title, t.Description,
        t.Type.ToString(), t.Status.ToString(),
        t.DueDate, t.CreatedAt,
        t.Staff?.Name ?? "", t.Student?.Name ?? ""
    );
}