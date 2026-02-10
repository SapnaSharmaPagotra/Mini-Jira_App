using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MiniJira.Core.DTOs;
using MiniJira.Core.Interfaces;
using MiniJira.Data.ApplicationDbContext;
using MiniJira.Domain.Entities;
using MiniJira.Core.Constants;

namespace MiniJira.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, string userId)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            AssigneeId = dto.AssigneeId,
            BoardId = dto.BoardId,
            Status = string.IsNullOrEmpty(dto.Status) ? "Todo" : dto.Status
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        await LogActivity(task.Id, "Created", Messages.TaskCreatedLog, userId);

        var taskWithAssignee = await _context.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == task.Id);

        return MapToDto(taskWithAssignee!);
    }

    public async Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto dto, string userId)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null) throw new KeyNotFoundException(Messages.TaskNotFound);

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.AssigneeId = dto.AssigneeId;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await LogActivity(taskId, "Updated", Messages.TaskUpdatedLog, userId);

        var taskWithAssignee = await _context.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == taskId);
        return MapToDto(taskWithAssignee!);
    }

    public async Task<int?> DeleteTaskAsync(int taskId, string userId)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task != null)
        {
            var boardId = task.BoardId;
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return boardId;
        }
        return null;
    }

    public async Task<TaskDto> MoveTaskAsync(int taskId, MoveTaskDto dto, string userId)
    {
        var task = await _context.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null) throw new KeyNotFoundException(Messages.TaskNotFound);

        var oldStatus = task.Status;
        task.Status = dto.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await LogActivity(taskId, "Moved", string.Format(Messages.TaskMovedLog, oldStatus, dto.Status), userId);

        return MapToDto(task);
    }

    public async Task<TaskDetailDto> GetTaskAsync(int taskId, string userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Comments)
                .ThenInclude(c => c.User)
            .Include(t => t.Attachments)
            .Include(t => t.ActivityLogs)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null) throw new KeyNotFoundException(Messages.TaskNotFound);

        var dto = new TaskDetailDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            BoardId = task.BoardId,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            CommentsCount = task.Comments.Count,
            AttachmentsCount = task.Attachments.Count,
            Comments = task.Comments.Select(c => new CommentDto
            {
                Id = c.Id,
                TaskId = c.TaskId,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserId = c.UserId,
                UserName = c.User?.FullName ?? "Unknown"
            }).ToList(),
            Attachments = task.Attachments.Select(a => new AttachmentDto
            {
                Id = a.Id,
                TaskId = a.TaskId,
                FileName = a.FileName,
                FilePath = a.FilePath,
                FileSize = a.FileSize,
                UploadedAt = a.UploadedAt,
                UploadedByUserName = "Unknown" 
            }).ToList(),
            ActivityLogs = task.ActivityLogs.OrderByDescending(l => l.Timestamp).Select(l => new ActivityLogDto
            {
                Id = l.Id,
                Action = l.Action,
                Description = l.Description,
                Timestamp = l.Timestamp,
                UserName = "System" 
            }).ToList()
        };

        return dto;
    }

    public async Task<CommentDto> AddCommentAsync(int taskId, CreateCommentDto dto, string userId)
    {
        var comment = new TaskComment
        {
            TaskId = taskId,
            UserId = userId,
            Content = dto.Content
        };

        _context.TaskComments.Add(comment);
        await _context.SaveChangesAsync();
        await LogActivity(taskId, "Commented", "Added a comment", userId);

        var user = await _context.Users.FindAsync(userId);

        return new CommentDto
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            UserId = comment.UserId,
            UserName = user?.FullName ?? "Unknown"
        };
    }

    public async Task<AttachmentDto> UploadAttachmentAsync(int taskId, Stream fileStream, string fileName, string contentType, long length, string userId)
    {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);
            
        var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
        
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(stream);
        }

        var attachment = new TaskAttachment
        {
            TaskId = taskId,
            UploadedByUserId = userId,
            FileName = fileName,
            FilePath = filePath,
            FileSize = length,
            ContentType = contentType
        };

        _context.TaskAttachments.Add(attachment);
        await _context.SaveChangesAsync();
        await LogActivity(taskId, "Uploaded", $"Uploaded {fileName}", userId);

        return new AttachmentDto
        {
            Id = attachment.Id,
            TaskId = attachment.TaskId,
            FileName = attachment.FileName,
            FilePath = attachment.FilePath,
            FileSize = attachment.FileSize,
            UploadedAt = attachment.UploadedAt,
            UploadedByUserName = "You" 
        };
    }

    public async Task<(Stream FileStream, string FileName, string ContentType)> GetAttachmentAsync(int attachmentId)
    {
        var attachment = await _context.TaskAttachments.FindAsync(attachmentId);
        if (attachment == null) throw new KeyNotFoundException(Messages.FileNotFound);

        if (!File.Exists(attachment.FilePath))
            throw new FileNotFoundException(Messages.FileNotFound);

        var stream = new FileStream(attachment.FilePath, FileMode.Open, FileAccess.Read);
        return (stream, attachment.FileName, attachment.ContentType);
    }

    private async Task LogActivity(int taskId, string action, string description, string userId)
    {
        var log = new TaskActivityLog
        {
            TaskId = taskId,
            Action = action,
            Description = description,
            UserId = userId
        };
        _context.TaskActivityLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TaskDto>> GetTasksByBoardAsync(int boardId)
    {
        var tasks = await _context.Tasks
            .Include(t => t.Assignee)
            .Where(t => t.BoardId == boardId)
            .ToListAsync();

        return tasks.Select(t => MapToDto(t)).ToList();
    }

    private TaskDto MapToDto(TaskItem t)
    {
        return new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Priority = t.Priority,
            Status = t.Status,
            DueDate = t.DueDate,
            CreatedAt = t.CreatedAt,
            BoardId = t.BoardId,
            AssigneeId = t.AssigneeId,
            AssigneeName = t.Assignee?.FullName
        };
    }
}
