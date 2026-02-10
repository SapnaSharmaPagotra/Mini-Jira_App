using MiniJira.Core.DTOs;

namespace MiniJira.Core.Interfaces;

public interface IBoardService
{
    Task<BoardDto> CreateBoardAsync(CreateBoardDto dto, string userId);
    Task<List<BoardDto>> GetUserBoardsAsync(string userId);
    Task<BoardDetailDto> GetBoardAsync(int boardId, string userId);
    Task AddMemberAsync(int boardId, string email, string requesterId);
    Task DeleteBoardAsync(int boardId, string requesterId);
    Task RemoveMemberAsync(int boardId, string userId, string requesterId);
}
