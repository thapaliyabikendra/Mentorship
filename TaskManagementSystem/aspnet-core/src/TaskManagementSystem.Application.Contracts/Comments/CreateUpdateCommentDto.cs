using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Comments;

public class CreateUpdateCommentDto
{
    [Required(ErrorMessage = "Task ID is required.")]
    public Guid TaskId { get; set; }

    [Required(ErrorMessage = "Content is required.")]
    [StringLength(2000, ErrorMessage = "Content must not exceed {1} characters.")]
    public string Content { get; set; }

    [Required(ErrorMessage = "Author ID is required.")]
    public Guid AuthorId { get; set; }
}
