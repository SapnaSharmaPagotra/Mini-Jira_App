using Microsoft.AspNetCore.SignalR;

namespace MiniJira_API.Hubs;

public class TaskHub : Hub
{
    
    public async Task JoinBoard(int boardId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Board-{boardId}");
    }

    public async Task LeaveBoard(int boardId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Board-{boardId}");
    }
    
   
}
