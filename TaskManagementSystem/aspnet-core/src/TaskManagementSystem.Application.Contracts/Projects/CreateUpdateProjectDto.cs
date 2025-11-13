using System;

namespace TaskManagementSystem.Projects;

public class CreateUpdateProjectDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Owner { get; set; }
}