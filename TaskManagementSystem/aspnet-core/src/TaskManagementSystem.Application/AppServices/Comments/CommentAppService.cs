using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using TaskManagementSystem.Comments;
using TaskManagementSystem.Common;
using TaskManagementSystem.Constants;
using TaskManagementSystem.Entities;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace TaskManagementSystem.AppServices.Comments;

public class CommentAppService : ApplicationService, ICommentAppService
{
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly ILogger<CommentAppService> _logger;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CommentAppService(IRepository<Comment, Guid> commentRepository,
        ILogger<CommentAppService> logger,
        ICurrentUser currentUser,
        IMapper mapper)
    {
        _commentRepository = commentRepository;
        _logger = logger;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    #region Public Methods

    /// <summary>
    /// Create a new Comment
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<CommentResponseDto>> CreateAsync(CreateUpdateCommentDto input)
    {
        try
        {
            _logger.LogInformation("CommentAppService - CreateAsync: Started by User: {UserId}", _currentUser?.Id);

            var comment = _mapper.Map<CreateUpdateCommentDto, Comment>(input);

            await _commentRepository.InsertAsync(comment);

            var commentDto = _mapper.Map<Comment, CommentDto>(comment);
            _logger.LogInformation("CommentAppService - CreateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<CommentResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new CommentResponseDto
                {
                    Id = commentDto.Id
                }
            };

            return response;
        }
        catch (UserFriendlyException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CommentAppService - CreateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Update an existing Comment
    /// </summary>
    /// <param name="id"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<CommentResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateCommentDto input)
    {
        try
        {
            _logger.LogInformation("CommentAppService - UpdateAsync: Started by User: {UserId}", _currentUser?.Id);
            var comment = await GetCommentAsync(id);

            _mapper.Map(input, comment);

            var commentDto = _mapper.Map<CommentDto>(comment);

            await _commentRepository.UpdateAsync(comment);

            _logger.LogInformation("CommentAppService - UpdateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<CommentResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new CommentResponseDto
                {
                    Id = commentDto.Id
                }
            };

            return response;
        }
        catch (UserFriendlyException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CommentAppService - UpdateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a list of Comments
    /// </summary>
    /// <param name="input"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<PagedResultDto<CommentDto>>> GetListAsync(PagedAndSortedResultRequestDto input, CommentFilter filter)
    {
        try
        {
            _logger.LogInformation("CommentAppService - GetListAsync: Started by User: {UserId}", _currentUser?.Id);

            if (input.Sorting.IsNullOrWhiteSpace())
            {
                input.Sorting = "CreationTime DESC";
            }

            filter.SearchKeyword = filter.SearchKeyword?.Trim()?.ToLower();

            var comments = await _commentRepository.GetQueryableAsync();

            var query = (from c in comments
                         select new CommentDto
                         {
                             Id = c.Id,
                             TaskId = c.TaskId,
                             Content = c.Content,
                             AuthorId = c.AuthorId,
                         })
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.SearchKeyword), x =>
                                                        x.Content.ToLower().Contains(filter.SearchKeyword)
                                                        )
                        .WhereIf(filter.TaskId.HasValue, x => x.TaskId == filter.TaskId.Value)
                        .WhereIf(filter.AuthorId.HasValue, x => x.AuthorId == filter.AuthorId.Value);

            var dtos = await AsyncExecuter.ToListAsync(query
                .OrderBy(input.Sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

            var totalCount = await query.CountAsync();

            _logger.LogInformation("CommentAppService - GetListAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser?.Id);

            var result = new PagedResultDto<CommentDto>(totalCount, dtos);
            return new ResponseDataDto<PagedResultDto<CommentDto>>()
            {
                Success = true,
                Code = 200,
                Message = CommonMessageConsts.DataRetrievedSuccessfully,
                Data = result
            };
        }
        catch (UserFriendlyException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CommentAppService - GetListAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a Comment by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<CommentDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("CommentAppService - GetAsync: Started by User: {UserId}", _currentUser.Id);

            var comment = await GetCommentAsync(id);
            var response = _mapper.Map<Comment, CommentDto>(comment);

            _logger.LogInformation("CommentAppService - GetAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser.Id);

            return new ResponseDataDto<CommentDto>
            {
                Code = 200,
                Success = true,
                Data = response
            };
        }
        catch (UserFriendlyException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CommentAppService - GetAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Delete a Comment by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<CommentResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("CommentAppService - DeleteAsync: Started by User: {UserId}", _currentUser.Id);

            await GetCommentAsync(id);
            await _commentRepository.DeleteAsync(id);
            _logger.LogInformation("CommentAppService - DeleteAsync: {message} by User: {UserId}", CommonMessageConsts.DataDeletedSuccessfully, _currentUser.Id);

            var response = new ResponseDataDto<CommentResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataDeletedSuccessfully,
                Data = new CommentResponseDto
                {
                    Id = id
                }
            };

            return response;
        }
        catch (UserFriendlyException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CommentAppService - DeleteAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    #endregion

    #region Private Method
    /// <summary>
    /// Retrieves the Comment by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private async Task<Comment> GetCommentAsync(Guid id)
    {
        var comment = await _commentRepository.FindAsync(x => x.Id == id);
        if (comment is null)
        {
            _logger.LogInformation("CommentAppService - GetCommentAsync: {Message} by User: {UserId}", "Comment not found", _currentUser.Id);
            throw new UserFriendlyException("Comment not found", "404");
        }
        return comment;
    }
    #endregion
}
