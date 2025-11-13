using System;

namespace TaskManagementSystem.TaskPriorities;

public class TaskPriorityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }
    public int Level { get; set; }
}
