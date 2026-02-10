using System.ComponentModel.DataAnnotations;

namespace MiniJira.Core.DTOs;

public class CreateBoardDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class BoardDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int MembersCount { get; set; }
}

public class BoardDetailDto : BoardDto
{
    public List<BoardMemberDto> Members { get; set; } = new();
    public List<TaskDto> Tasks { get; set; } = new();
}

public class BoardMemberDto
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class AddMemberDto
{
    [Required]
    public string Email { get; set; } = string.Empty;
}
