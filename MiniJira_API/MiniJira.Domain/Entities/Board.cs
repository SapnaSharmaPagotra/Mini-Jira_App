using System.ComponentModel.DataAnnotations;

namespace MiniJira.Domain.Entities;

public class Board
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
    public ICollection<BoardMember> Members { get; set; } = new List<BoardMember>();
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
