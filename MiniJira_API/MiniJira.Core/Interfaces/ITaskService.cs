using Microsoft.AspNetCore.Http;
using MiniJira.Core.DTOs;

namespace MiniJira.Core.Interfaces;

public interface ITaskService
{
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, string userId);
    Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto dto, string userId);
    Task<int?> DeleteTaskAsync(int taskId, string userId);
    Task<TaskDto> MoveTaskAsync(int taskId, MoveTaskDto dto, string userId);
    Task<TaskDetailDto> GetTaskAsync(int taskId, string userId);
    Task<CommentDto> AddCommentAsync(int taskId, CreateCommentDto dto, string userId);
    Task<AttachmentDto> UploadAttachmentAsync(int taskId, Stream fileStream, string fileName, string contentType, long length, string userId);
    Task<(Stream FileStream, string FileName, string ContentType)> GetAttachmentAsync(int attachmentId);
    Task<List<TaskDto>> GetTasksByBoardAsync(int boardId);
}
