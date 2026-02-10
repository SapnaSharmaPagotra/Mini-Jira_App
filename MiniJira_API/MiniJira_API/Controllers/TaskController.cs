using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MiniJira.Core.DTOs;
using MiniJira.Core.Interfaces;
using MiniJira_API.Hubs;
using MiniJira.Core.Constants;

namespace MiniJira_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IHubContext<TaskHub> _hubContext;

    public TaskController(ITaskService taskService, IHubContext<TaskHub> hubContext)
    {
        _taskService = taskService;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateTaskDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var task = await _taskService.CreateTaskAsync(dto, userId);
        
        await _hubContext.Clients.Group($"Board-{dto.BoardId}").SendAsync("TaskCreated", task);
        await _hubContext.Clients.Group($"Board-{dto.BoardId}").SendAsync("ActivityLogged", new { taskId = task.Id, action = "Created", description = "Task created", timestamp = DateTime.UtcNow, userName = User.Identity?.Name ?? "System" });
        
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpGet("board/{boardId}")]
    public async Task<IActionResult> GetBoardTasks(int boardId)
    {
        var tasks = await _taskService.GetTasksByBoardAsync(boardId);
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        try
        {
            var task = await _taskService.GetTaskAsync(id, userId);
            return Ok(task);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        try
        {
            var task = await _taskService.UpdateTaskAsync(id, dto, userId);
            
            await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("TaskUpdated", task);
            await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("ActivityLogged", new { taskId = task.Id, action = "Updated", description = "Task details updated", timestamp = DateTime.UtcNow, userName = User.Identity?.Name ?? "System" });
            
            return Ok(task);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("{id}/move")]
    public async Task<IActionResult> MoveTask(int id, MoveTaskDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        try
        {
            var task = await _taskService.MoveTaskAsync(id, dto, userId);
            
            await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("TaskMoved", task);
            await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("ActivityLogged", new { taskId = task.Id, action = "Moved", description = $"Moved task to {dto.Status}", timestamp = DateTime.UtcNow, userName = User.Identity?.Name ?? "System" });
            
            return Ok(task);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var boardId = await _taskService.DeleteTaskAsync(id, userId);
        
        if (boardId.HasValue)
        {
            await _hubContext.Clients.Group($"Board-{boardId}").SendAsync("TaskDeleted", id);
        }
        
        return NoContent();
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, CreateCommentDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var comment = await _taskService.AddCommentAsync(id, dto, userId);
        
        // Fetch task to get BoardId for SignalR group
        var task = await _taskService.GetTaskAsync(id, userId);
        await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("CommentAdded", comment);
        await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("ActivityLogged", new { taskId = id, action = "Commented", description = "Added a comment", timestamp = DateTime.UtcNow, userName = User.Identity?.Name ?? "System" });

        return Ok(comment);
    }

    [HttpPost("{id}/attachments")]
    public async Task<IActionResult> UploadAttachment(int id, IFormFile file)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        if (file == null || file.Length == 0)
            return BadRequest(Messages.FileEmpty);

        using var stream = file.OpenReadStream();
        var attachment = await _taskService.UploadAttachmentAsync(id, stream, file.FileName, file.ContentType, file.Length, userId);
        
        // Fetch task to get BoardId for SignalR group
        var task = await _taskService.GetTaskAsync(id, userId);
        await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("FileUploaded", attachment);
        await _hubContext.Clients.Group($"Board-{task.BoardId}").SendAsync("ActivityLogged", new { taskId = id, action = "Uploaded", description = $"Uploaded {file.FileName}", timestamp = DateTime.UtcNow, userName = User.Identity?.Name ?? "System" });
        
        return Ok(attachment);
    }

    [HttpGet("attachments/{attachmentId}/download")]
    public async Task<IActionResult> GetAttachment(int attachmentId)
    {
        try
        {
            var (stream, fileName, contentType) = await _taskService.GetAttachmentAsync(attachmentId);
            return File(stream, contentType, fileName);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
    }
}
