using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TaskManagementSystem.Entities;

public class TaskItem : AuditedAggregateRoot<Guid>
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Guid ProjectId { get; set; }
    public Guid AssignedTo { get; set; }
    public string Status { get; set; }
    public string Priority { get; set; }
    public DateTime? DueDate { get; set; }
}
