using AutoMapper;
using TaskManagementSystem.Comments;
using TaskManagementSystem.Entities;
using TaskManagementSystem.Projects;
using TaskManagementSystem.TaskPriorities;
using TaskManagementSystem.TaskStatuses;
using TaskManagementSystem.Tasks;

namespace TaskManagementSystem;

public class TaskManagementSystemApplicationAutoMapperProfile : Profile
{
    public TaskManagementSystemApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        // Project mappings
        CreateMap<CreateUpdateProjectDto, Project>();
        CreateMap<Project, ProjectDto>();

        // TaskItem mappings
        CreateMap<CreateUpdateTaskItemDto, TaskItem>();
        CreateMap<TaskItem, TaskItemDto>();

        // Comment mappings
        CreateMap<CreateUpdateCommentDto, Comment>();
        CreateMap<Comment, CommentDto>();

        // TaskStatus mappings
        CreateMap<CreateUpdateTaskStatusDto, TaskStatus>();
        CreateMap<TaskStatus, TaskStatusDto>();

        // TaskPriority mappings
        CreateMap<CreateUpdateTaskPriorityDto, TaskPriority>();
        CreateMap<TaskPriority, TaskPriorityDto>();
    }
}
