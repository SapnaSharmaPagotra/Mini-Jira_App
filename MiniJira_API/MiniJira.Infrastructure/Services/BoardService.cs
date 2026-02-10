using Microsoft.EntityFrameworkCore;
using MiniJira.Core.DTOs;
using MiniJira.Core.Interfaces;
using MiniJira.Data.ApplicationDbContext;
using MiniJira.Domain.Entities;
using MiniJira.Core.Constants;

namespace MiniJira.Infrastructure.Services;

public class BoardService : IBoardService
{
    private readonly AppDbContext _context;
    private readonly IAuthService _authService; // Maybe not needed here

    public BoardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BoardDto> CreateBoardAsync(CreateBoardDto dto, string userId)
    {
        var board = new Board
        {
            Name = dto.Name,
            Description = dto.Description,
            OwnerId = userId
        };

        _context.Boards.Add(board);
        await _context.SaveChangesAsync();

        // Add owner as member
        var member = new BoardMember
        {
            BoardId = board.Id,
            UserId = userId
        };
        _context.BoardMembers.Add(member);
        await _context.SaveChangesAsync();
        
        // Fetch owner name
        var owner = await _context.Users.FindAsync(userId);

        return new BoardDto
        {
            Id = board.Id,
            Name = board.Name,
            Description = board.Description,
            OwnerId = board.OwnerId,
            OwnerName = owner?.FullName ?? "Unknown",
            CreatedAt = board.CreatedAt,
            MembersCount = 1
        };
    }

    public async Task<List<BoardDto>> GetUserBoardsAsync(string userId)
    {
        var boards = await _context.BoardMembers
            .Where(bm => bm.UserId == userId)
            .Include(bm => bm.Board)
            .ThenInclude(b => b!.Owner)
            .Select(bm => bm.Board)
            .ToListAsync();

        var dtos = new List<BoardDto>();
        foreach(var b in boards)
        {
            if(b == null) continue;
            var createdBy = b.Owner?.FullName ?? "Unknown";
            var membersCount = await _context.BoardMembers.CountAsync(m => m.BoardId == b.Id);
            
            dtos.Add(new BoardDto
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                OwnerId = b.OwnerId,
                OwnerName = createdBy,
                CreatedAt = b.CreatedAt,
                MembersCount = membersCount
            });
        }
        return dtos;
    }

    public async Task<BoardDetailDto> GetBoardAsync(int boardId, string userId)
    {
        var isMember = await _context.BoardMembers.AnyAsync(bm => bm.BoardId == boardId && bm.UserId == userId);
        if (!isMember) throw new UnauthorizedAccessException("You are not a member of this board");

        var board = await _context.Boards
            .Include(b => b.Owner)
            .Include(b => b.Members)
                .ThenInclude(m => m.User)
            .Include(b => b.Tasks)
                .ThenInclude(t => t.Assignee)
            .FirstOrDefaultAsync(b => b.Id == boardId);

        if (board == null) throw new KeyNotFoundException("Board not found");

        var dto = new BoardDetailDto
        {
            Id = board.Id,
            Name = board.Name,
            Description = board.Description,
            OwnerId = board.OwnerId,
            OwnerName = board.Owner?.FullName ?? "Unknown",
            CreatedAt = board.CreatedAt,
            MembersCount = board.Members.Count,
            Members = board.Members.Select(m => new BoardMemberDto
            {
                UserId = m.UserId,
                FullName = m.User?.FullName ?? "Unknown",
                Email = m.User?.Email ?? "Unknown"
            }).ToList(),
            Tasks = board.Tasks.Select(t => new TaskDto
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
                AssigneeName = t.Assignee?.FullName,
                CommentsCount = 0, // Should load if needed
                AttachmentsCount = 0 // Should load if needed
            }).ToList()
        };

        // Optimize counts later
        return dto;
    }

    public async Task AddMemberAsync(int boardId, string email, string requesterId)
    {
        var board = await _context.Boards.FindAsync(boardId);
        if (board == null) throw new KeyNotFoundException(Messages.BoardNotFound);

        if (board.OwnerId != requesterId) throw new UnauthorizedAccessException(Messages.OnlyOwnerCanAddMembers);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) throw new KeyNotFoundException(Messages.UserNotFound);

        var exists = await _context.BoardMembers.AnyAsync(bm => bm.BoardId == boardId && bm.UserId == user.Id);
        if (exists) return; // Already a member

        _context.BoardMembers.Add(new BoardMember
        {
            BoardId = boardId,
            UserId = user.Id
        });
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBoardAsync(int boardId, string requesterId)
    {
        var board = await _context.Boards.FindAsync(boardId);
        if (board == null) throw new KeyNotFoundException(Messages.BoardNotFound);

        if (board.OwnerId != requesterId) throw new UnauthorizedAccessException(Messages.OnlyOwnerCanDeleteBoard);

        _context.Boards.Remove(board);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveMemberAsync(int boardId, string userId, string requesterId)
    {
        var board = await _context.Boards.FindAsync(boardId);
        if (board == null) throw new KeyNotFoundException(Messages.BoardNotFound);

        // Only owner or the member themselves can remove themselves? 
        // User said "Admin dashboard" delete member, but usually board owner manages members.
        if (board.OwnerId != requesterId) throw new UnauthorizedAccessException(Messages.OnlyOwnerCanRemoveMembers);

        if (userId == board.OwnerId) throw new InvalidOperationException("Cannot remove the owner from the board");

        var member = await _context.BoardMembers.FirstOrDefaultAsync(bm => bm.BoardId == boardId && bm.UserId == userId);
        if (member != null)
        {
            _context.BoardMembers.Remove(member);
            await _context.SaveChangesAsync();
        }
    }
}
