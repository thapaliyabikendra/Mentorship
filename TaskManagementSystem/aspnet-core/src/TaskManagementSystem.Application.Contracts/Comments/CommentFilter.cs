using System;

namespace TaskManagementSystem.Comments;

public class CommentFilter
{
    public string? SearchKeyword { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? AuthorId { get; set; }
}
