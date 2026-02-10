namespace MiniJira.Core.Constants;

public static class Messages
{
    // Auth
    public const string InvalidCredentials = "Invalid email or password";
    public const string UserRegistrationFailed = "User registration failed";

    // Board
    public const string BoardNotFound = "Board not found";
    public const string NotBoardMember = "You are not a member of this board";
    public const string OnlyOwnerCanAddMembers = "Only owner can add members";
    public const string UserNotFound = "User not found";
    public const string MemberAddedSuccess = "Member added successfully";

    // Task
    public const string TaskNotFound = "Task not found";
    public const string TaskCreatedLog = "Task created";
    public const string TaskUpdatedLog = "Task details updated";
    public const string TaskMovedLog = "Moved from {0} to {1}";
    public const string TaskCommentedLog = "Added a comment";
    public const string TaskUploadedLog = "Uploaded {0}";
    public const string FileEmpty = "File is empty";
    public const string FileNotFound = "File not found";
    public const string OnlyOwnerCanDeleteBoard = "Only the board owner can delete the board.";
    public const string OnlyOwnerCanRemoveMembers = "Only the board owner can remove members.";
}
