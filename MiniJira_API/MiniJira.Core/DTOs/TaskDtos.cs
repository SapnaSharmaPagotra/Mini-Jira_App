using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MiniJira.Core.DTOs;

public class CreateTaskDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public string? AssigneeId { get; set; }
    public int BoardId { get; set; }
    public string Status { get; set; } = "Todo";
}

public class UpdateTaskDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public string? AssigneeId { get; set; }
}

public class MoveTaskDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public int BoardId { get; set; }
    public string? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public int CommentsCount { get; set; }
    public int AttachmentsCount { get; set; }
}

public class TaskDetailDto : TaskDto
{
    public List<CommentDto> Comments { get; set; } = new();
    public List<AttachmentDto> Attachments { get; set; } = new();
    public List<ActivityLogDto> ActivityLogs { get; set; } = new();
}

public class CommentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}

public class CreateCommentDto
{
    [Required]
    public string Content { get; set; } = string.Empty;
}

public class AttachmentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; }
    public string UploadedByUserName { get; set; } = string.Empty;
}

public class ActivityLogDto
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string UserName { get; set; } = string.Empty;
}

public class DashboardStatsDto
{
    public List<StatusCountDto> TaskCountByStatus { get; set; } = new();
    public List<UserCountDto> TaskCountByUser { get; set; } = new();
    public CompletionStatsDto CompletedVsPending { get; set; } = new();
}

public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class UserCountDto
{
    public string User { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CompletionStatsDto
{
    public int Completed { get; set; }
    public int Pending { get; set; }
}
