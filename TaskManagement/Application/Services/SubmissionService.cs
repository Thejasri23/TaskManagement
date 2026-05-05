using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


using TaskStatusEnum = TaskManagement.Domain.Entities.TaskStatus;
namespace TaskManagement.Application.Services;

public class SubmissionService : ISubmissionService
{
    private readonly AppDbContext _db;
    public SubmissionService(AppDbContext db) => _db = db;

    public async Task<SubmissionResponseDto?> SubmitTaskAsync(SubmitTaskDto dto, int studentId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == dto.TaskId && t.StudentId == studentId);
        if (task == null) return null;

        var submission = new TaskSubmission
        {
            TaskId = dto.TaskId,
            StudentId = studentId,
            Content = dto.Content
        };

        if (task.Status == TaskStatusEnum.Pending)
            task.Status = TaskStatusEnum.InProgress;

        _db.Submissions.Add(submission);
        await _db.SaveChangesAsync();
        await _db.Entry(submission).Reference(s => s.Task).LoadAsync();
        await _db.Entry(submission).Reference(s => s.Student).LoadAsync();

        return MapSubmission(submission);
    }

    public async Task<IEnumerable<SubmissionResponseDto>> GetSubmissionsByTaskAsync(int taskId)
    {
        var subs = await _db.Submissions
            .Include(s => s.Task).Include(s => s.Student)
            .Where(s => s.TaskId == taskId)
            .OrderByDescending(s => s.SubmittedAt).ToListAsync();
        return subs.Select(MapSubmission);
    }

    public async Task<IEnumerable<SubmissionResponseDto>> GetMySubmissionsAsync(int studentId)
    {
        var subs = await _db.Submissions
            .Include(s => s.Task).Include(s => s.Student)
            .Where(s => s.StudentId == studentId)
            .OrderByDescending(s => s.SubmittedAt).ToListAsync();
        return subs.Select(MapSubmission);
    }

    public async Task<bool> GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto, int staffId)
    {
        var sub = await _db.Submissions
            .Include(s => s.Task)
            .FirstOrDefaultAsync(s => s.Id == submissionId);

        if (sub == null || sub.Task.StaffId != staffId) return false;

        sub.Remarks = dto.Remarks;
        sub.Score = dto.Score;
        sub.IsGraded = true;
        sub.Task.Status = TaskStatusEnum.Completed;

        await _db.SaveChangesAsync();
        return true;
    }

    private static SubmissionResponseDto MapSubmission(TaskSubmission s) => new(
        s.Id, s.TaskId,
        s.Task?.Title ?? "",
        s.Task?.Type.ToString() ?? "",
        s.Content, s.Remarks, s.Score,
        s.IsGraded, s.SubmittedAt,
        s.Student?.Name ?? ""
    );
}