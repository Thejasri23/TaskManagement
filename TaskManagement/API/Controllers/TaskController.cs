using System.Security.Claims;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _tasks;
    public TasksController(ITaskService tasks) => _tasks = tasks;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>[Staff] Create and assign a task to a student</summary>
    [HttpPost]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        var task = await _tasks.CreateTaskAsync(dto, UserId);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    /// <summary>[Staff] Get all tasks</summary>
    [HttpGet]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _tasks.GetAllTasksAsync());

    /// <summary>[Staff] Get tasks I created</summary>
    [HttpGet("my-assigned")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> GetMyAssigned() =>
        Ok(await _tasks.GetTasksByStaffAsync(UserId));

    /// <summary>[Student] Get tasks assigned to me</summary>
    [HttpGet("my-tasks")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyTasks() =>
        Ok(await _tasks.GetTasksByStudentAsync(UserId));

    /// <summary>Get a task by ID (both roles can view)</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _tasks.GetTaskByIdAsync(id);
        return task == null ? NotFound() : Ok(task);
    }

    /// <summary>[Staff] Update task status</summary>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
    {
        var ok = await _tasks.UpdateTaskStatusAsync(id, dto.Status, UserId);
        return ok ? NoContent() : BadRequest(new { message = "Task not found or invalid status." });
    }

    /// <summary>[Staff] Delete a task</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _tasks.DeleteTaskAsync(id, UserId);
        return ok ? NoContent() : NotFound();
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
//public class TasksController : ControllerBase
//{
//    private readonly ITaskService _tasks;
//    public TasksController(ITaskService tasks) => _tasks = tasks;

//    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

//    /// <summary>[Staff] Create and assign a task to a student</summary>
//    [HttpPost]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
//    {
//        var task = await _tasks.CreateTaskAsync(dto, UserId);
//        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
//    }

//    /// <summary>[Staff] Get all tasks</summary>
//    [HttpGet]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> GetAll() =>
//        Ok(await _tasks.GetAllTasksAsync());

//    /// <summary>[Staff] Get tasks I created</summary>
//    [HttpGet("my-assigned")]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> GetMyAssigned() =>
//        Ok(await _tasks.GetTasksByStaffAsync(UserId));

//    /// <summary>[Student] Get tasks assigned to me</summary>
//    [HttpGet("my-tasks")]
//    [Authorize(Roles = "Student")]
//    public async Task<IActionResult> GetMyTasks() =>
//        Ok(await _tasks.GetTasksByStudentAsync(UserId));

//    /// <summary>Get a task by ID</summary>
//    [HttpGet("{id}")]
//    public async Task<IActionResult> GetById(int id)
//    {
//        var task = await _tasks.GetTaskByIdAsync(id);
//        return task == null ? NotFound() : Ok(task);
//    }

//    /// <summary>[Staff] Update task status</summary>
//    [HttpPatch("{id}/status")]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
//    {
//        var ok = await _tasks.UpdateTaskStatusAsync(id, dto.Status, UserId);
//        return ok ? NoContent() : BadRequest(new { message = "Task not found or invalid status." });
//    }

//    /// <summary>[Staff] Delete a task</summary>
//    [HttpDelete("{id}")]
//    [Authorize(Roles = "Staff")]
//    public async Task<IActionResult> Delete(int id)
//    {
//        var ok = await _tasks.DeleteTaskAsync(id, UserId);
//        return ok ? NoContent() : NotFound();
//    }
//}