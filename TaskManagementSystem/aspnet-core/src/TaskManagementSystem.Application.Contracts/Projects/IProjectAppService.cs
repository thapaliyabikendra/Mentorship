using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using TaskManagementSystem.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TaskManagementSystem.Projects;

public interface IProjectAppService : IApplicationService
{
    Task<ResponseDataDto<ProjectResponseDto>> CreateAsync(CreateUpdateProjectDto input);
    Task<ResponseDataDto<ProjectResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateProjectDto input);
    Task<ResponseDataDto<PagedResultDto<ProjectDto>>> GetListAsync(PagedAndSortedResultRequestDto input, ProjectFilter filter);
    Task<ResponseDataDto<ProjectDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id);
    Task<ResponseDataDto<ProjectResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id);
}
