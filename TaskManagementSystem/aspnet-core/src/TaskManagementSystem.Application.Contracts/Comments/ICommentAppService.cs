using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using TaskManagementSystem.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TaskManagementSystem.Comments;

public interface ICommentAppService : IApplicationService
{
    Task<ResponseDataDto<CommentResponseDto>> CreateAsync(CreateUpdateCommentDto input);
    Task<ResponseDataDto<CommentResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateCommentDto input);
    Task<ResponseDataDto<PagedResultDto<CommentDto>>> GetListAsync(PagedAndSortedResultRequestDto input, CommentFilter filter);
    Task<ResponseDataDto<CommentDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id);
    Task<ResponseDataDto<CommentResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id);
}
