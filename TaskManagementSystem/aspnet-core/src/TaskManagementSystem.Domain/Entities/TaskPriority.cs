using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TaskManagementSystem.Entities;

public class TaskPriority : AuditedAggregateRoot<Guid>
{
    public string Name { get; set; }
    public string Color { get; set; }
    public int Level { get; set; }
}
