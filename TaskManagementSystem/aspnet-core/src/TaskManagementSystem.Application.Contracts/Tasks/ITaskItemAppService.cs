using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using TaskManagementSystem.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TaskManagementSystem.Tasks;

public interface ITaskItemAppService : IApplicationService
{
    Task<ResponseDataDto<TaskItemResponseDto>> CreateAsync(CreateUpdateTaskItemDto input);
    Task<ResponseDataDto<TaskItemResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateTaskItemDto input);
    Task<ResponseDataDto<PagedResultDto<TaskItemDto>>> GetListAsync(PagedAndSortedResultRequestDto input, TaskItemFilter filter);
    Task<ResponseDataDto<TaskItemDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id);
    Task<ResponseDataDto<TaskItemResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id);
}
