using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TaskManagementSystem.Entities;

public class Project : AuditedAggregateRoot<Guid>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Owner { get; set; }
}
