using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TaskManagementSystem.Entities;

public class Comment : AuditedAggregateRoot<Guid>
{
    public Guid TaskId { get; set; }
    public string Content { get; set; }
    public Guid AuthorId { get; set; }
}
