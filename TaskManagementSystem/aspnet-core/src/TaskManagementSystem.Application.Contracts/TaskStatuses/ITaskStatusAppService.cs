using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using TaskManagementSystem.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TaskManagementSystem.TaskStatuses;

public interface ITaskStatusAppService : IApplicationService
{
    Task<ResponseDataDto<TaskStatusResponseDto>> CreateAsync(CreateUpdateTaskStatusDto input);
    Task<ResponseDataDto<TaskStatusResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateTaskStatusDto input);
    Task<ResponseDataDto<PagedResultDto<TaskStatusDto>>> GetListAsync(PagedAndSortedResultRequestDto input, TaskStatusFilter filter);
    Task<ResponseDataDto<TaskStatusDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id);
    Task<ResponseDataDto<TaskStatusResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id);
}
