using System;

namespace TaskManagementSystem.Tasks;

public class CreateUpdateTaskItemDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Guid ProjectId { get; set; }
    public Guid AssignedTo { get; set; }
    public string Status { get; set; }
    public string Priority { get; set; }
    public DateTime? DueDate { get; set; }
}