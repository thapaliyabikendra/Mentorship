using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using TaskManagementSystem.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TaskManagementSystem.TaskPriorities;

public interface ITaskPriorityAppService : IApplicationService
{
    Task<ResponseDataDto<TaskPriorityResponseDto>> CreateAsync(CreateUpdateTaskPriorityDto input);
    Task<ResponseDataDto<TaskPriorityResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateTaskPriorityDto input);
    Task<ResponseDataDto<PagedResultDto<TaskPriorityDto>>> GetListAsync(PagedAndSortedResultRequestDto input, TaskPriorityFilter filter);
    Task<ResponseDataDto<TaskPriorityDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id);
    Task<ResponseDataDto<TaskPriorityResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id);
}
