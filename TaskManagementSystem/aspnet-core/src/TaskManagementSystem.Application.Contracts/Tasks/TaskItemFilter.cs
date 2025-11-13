using System;

namespace TaskManagementSystem.Tasks;

public class TaskItemFilter
{
    public string? SearchKeyword { get; set; }
    public Guid? ProjectId { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
}
