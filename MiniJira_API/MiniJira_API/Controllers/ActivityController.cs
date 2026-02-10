using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniJira.Core.Interfaces;

namespace MiniJira_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ActivityController : ControllerBase
{
    private readonly ITaskService _taskService;

    public ActivityController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("task/{taskId}")]
    public async Task<IActionResult> GetActivities(int taskId)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var task = await _taskService.GetTaskAsync(taskId, userId);
        return Ok(task.ActivityLogs);
    }
}
