using System.Security.Claims;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissions;
    public SubmissionsController(ISubmissionService submissions) => _submissions = submissions;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>[Student] Submit a task</summary>
    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Submit([FromBody] SubmitTaskDto dto)
    {
        var result = await _submissions.SubmitTaskAsync(dto, UserId);
        return result == null
            ? BadRequest(new { message = "Task not found or not assigned to you." })
            : Ok(result);
    }

    /// <summary>[Student] View all my submissions</summary>
    [HttpGet("mine")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMine() =>
        Ok(await _submissions.GetMySubmissionsAsync(UserId));

    /// <summary>[Staff] View all submissions for a task</summary>
    [HttpGet("task/{taskId}")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> GetByTask(int taskId) =>
        Ok(await _submissions.GetSubmissionsByTaskAsync(taskId));

    /// <summary>[Staff] Grade a submission</summary>
    [HttpPatch("{id}/grade")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> Grade(int id, [FromBody] GradeSubmissionDto dto)
    {
        var ok = await _submissions.GradeSubmissionAsync(id, dto, UserId);
        return ok
            ? NoContent()
            : NotFound(new { message = "Submission not found or not your task." });
    }
}








//using System.Security.Claims;
//using TaskManagement.Application.DTOs;
//using TaskManagement.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace TaskManagement.API.Controllers;

//[ApiController]
//[Route("api/[controller]")]
//[Authorize]
//public class SubmissionsController : ControllerBase
//{
//    private readonly ISubmissionService _submissions;
//    public SubmissionsController(ISubmissionService submissions) => _submissions = submissions;

//    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

//    /// <summary>[Student] Submit a task — 2 params only: TaskId + Content</summary>
//    [HttpPost]
//    [Authorize(Roles = "Student")]
//    public async Task<IActionResult> Submit([FromBody] SubmitTaskDto dto)
//    {
//        var result = await _submissions.SubmitTaskAsync(dto, UserId);
//        if (result == null)
//            return BadRequest(new { message = "Task not found or not assigned to you." });
//        return Ok(result);
//    }

//    /// <summary>[Student] View all my submissions</summary>
//    [HttpGet("mine")]
//    [Authorize(Roles = "Student")]
//    public async Task<IActionResult> GetMine() =>
//        Ok(await _submissions.GetMySubmissionsAsync(UserId));

//    /// <summary>[Staff] View all submissions for a task</summary>
//    [HttpGet("task/{taskId}")]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> GetByTask(int taskId) =>
//        Ok(await _submissions.GetSubmissionsByTaskAsync(taskId));

//    /// <summary>[Staff] Grade a submission</summary>
//    [HttpPatch("{id}/grade")]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> Grade(int id, [FromBody] GradeSubmissionDto dto)
//    {
//        var ok = await _submissions.GradeSubmissionAsync(id, dto, UserId);
//        return ok ? NoContent() : NotFound(new { message = "Submission not found or not your task." });
//    }
//}