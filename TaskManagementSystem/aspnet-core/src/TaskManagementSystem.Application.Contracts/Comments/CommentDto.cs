using System;

namespace TaskManagementSystem.Comments;

public class CommentDto
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public string Content { get; set; }
    public Guid AuthorId { get; set; }
}
