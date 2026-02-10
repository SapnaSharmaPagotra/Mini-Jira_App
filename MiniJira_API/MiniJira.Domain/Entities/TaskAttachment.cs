using System.ComponentModel.DataAnnotations;

namespace MiniJira.Domain.Entities;

public class TaskAttachment
{
    public int Id { get; set; }

    [Required]
    public string FileName { get; set; } = string.Empty; 
    [Required]
    public string FilePath { get; set; } = string.Empty;

    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int TaskId { get; set; }
    public TaskItem? Task { get; set; }

    public string UploadedByUserId { get; set; } = string.Empty;
}
