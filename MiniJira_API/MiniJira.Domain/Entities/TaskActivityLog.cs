using System.ComponentModel.DataAnnotations;

namespace MiniJira.Domain.Entities;

public class TaskActivityLog
{
    public int Id { get; set; }

    [Required]
    public string Action { get; set; } = string.Empty; 

    public string Description { get; set; } = string.Empty; 

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public int TaskId { get; set; }
    public TaskItem? Task { get; set; }

    public string UserId { get; set; } = string.Empty; 
}
