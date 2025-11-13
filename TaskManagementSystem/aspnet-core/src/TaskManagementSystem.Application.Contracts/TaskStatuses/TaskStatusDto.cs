using System;

namespace TaskManagementSystem.TaskStatuses;

public class TaskStatusDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }
    public int Order { get; set; }
}
