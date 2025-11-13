using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using TaskManagementSystem.Common;
using TaskManagementSystem.Constants;
using TaskManagementSystem.Entities;
using TaskManagementSystem.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace TaskManagementSystem.AppServices.Tasks;

public class TaskItemAppService : ApplicationService, ITaskItemAppService
{
    private readonly IRepository<TaskItem, Guid> _taskItemRepository;
    private readonly ILogger<TaskItemAppService> _logger;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUpdateTaskItemDto> _validator;

    public TaskItemAppService(IRepository<TaskItem, Guid> taskItemRepository,
        ILogger<TaskItemAppService> logger,
        ICurrentUser currentUser,
        IMapper mapper,
        IValidator<CreateUpdateTaskItemDto> validator)
    {
        _taskItemRepository = taskItemRepository;
        _logger = logger;
        _currentUser = currentUser;
        _mapper = mapper;
        _validator = validator;
    }

    #region Public Methods

    /// <summary>
    /// Create a new TaskItem
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskItemResponseDto>> CreateAsync(CreateUpdateTaskItemDto input)
    {
        try
        {
            _logger.LogInformation("TaskItemAppService - CreateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var taskItem = _mapper.Map<CreateUpdateTaskItemDto, TaskItem>(input);

            await _taskItemRepository.InsertAsync(taskItem);

            var taskItemDto = _mapper.Map<TaskItem, TaskItemDto>(taskItem);
            _logger.LogInformation("TaskItemAppService - CreateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<TaskItemResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new TaskItemResponseDto
                {
                    Id = taskItemDto.Id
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
            _logger.LogError(ex, "TaskItemAppService - CreateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Update an existing TaskItem
    /// </summary>
    /// <param name="id"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskItemResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateTaskItemDto input)
    {
        try
        {
            _logger.LogInformation("TaskItemAppService - UpdateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var taskItem = await GetTaskItemAsync(id);

            _mapper.Map(input, taskItem);

            var taskItemDto = _mapper.Map<TaskItemDto>(taskItem);

            await _taskItemRepository.UpdateAsync(taskItem);

            _logger.LogInformation("TaskItemAppService - UpdateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<TaskItemResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new TaskItemResponseDto
                {
                    Id = taskItemDto.Id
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
            _logger.LogError(ex, "TaskItemAppService - UpdateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a list of TaskItems
    /// </summary>
    /// <param name="input"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<PagedResultDto<TaskItemDto>>> GetListAsync(PagedAndSortedResultRequestDto input, TaskItemFilter filter)
    {
        try
        {
            _logger.LogInformation("TaskItemAppService - GetListAsync: Started by User: {UserId}", _currentUser?.Id);

            if (input.Sorting.IsNullOrWhiteSpace())
            {
                input.Sorting = "Title";
            }

            filter.SearchKeyword = filter.SearchKeyword?.Trim()?.ToLower();

            var taskItems = await _taskItemRepository.GetQueryableAsync();

            var query = (from t in taskItems
                         select new TaskItemDto
                         {
                             Id = t.Id,
                             Title = t.Title,
                             Description = t.Description,
                             ProjectId = t.ProjectId,
                             AssignedTo = t.AssignedTo,
                             Status = t.Status,
                             Priority = t.Priority,
                             DueDate = t.DueDate,
                         })
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.SearchKeyword), x =>
                                                        x.Title.ToLower().Contains(filter.SearchKeyword) ||
                                                        x.Description != null && x.Description.ToLower().Contains(filter.SearchKeyword)
                                                        )
                        .WhereIf(filter.ProjectId.HasValue, x => x.ProjectId == filter.ProjectId.Value)
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.Status), x => x.Status == filter.Status)
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.Priority), x => x.Priority == filter.Priority);

            var dtos = await AsyncExecuter.ToListAsync(query
                .OrderBy(input.Sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

            var totalCount = await query.CountAsync();

            _logger.LogInformation("TaskItemAppService - GetListAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser?.Id);

            var result = new PagedResultDto<TaskItemDto>(totalCount, dtos);
            return new ResponseDataDto<PagedResultDto<TaskItemDto>>()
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
            _logger.LogError(ex, "TaskItemAppService - GetListAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a TaskItem by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskItemDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("TaskItemAppService - GetAsync: Started by User: {UserId}", _currentUser.Id);

            var taskItem = await GetTaskItemAsync(id);
            var response = _mapper.Map<TaskItem, TaskItemDto>(taskItem);

            _logger.LogInformation("TaskItemAppService - GetAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser.Id);

            return new ResponseDataDto<TaskItemDto>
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
            _logger.LogError(ex, "TaskItemAppService - GetAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Delete a TaskItem by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskItemResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("TaskItemAppService - DeleteAsync: Started by User: {UserId}", _currentUser.Id);

            await GetTaskItemAsync(id);
            await _taskItemRepository.DeleteAsync(id);
            _logger.LogInformation("TaskItemAppService - DeleteAsync: {message} by User: {UserId}", CommonMessageConsts.DataDeletedSuccessfully, _currentUser.Id);

            var response = new ResponseDataDto<TaskItemResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataDeletedSuccessfully,
                Data = new TaskItemResponseDto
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
            _logger.LogError(ex, "TaskItemAppService - DeleteAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    #endregion

    #region Private Method
    /// <summary>
    /// Retrieves the TaskItem by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private async Task<TaskItem> GetTaskItemAsync(Guid id)
    {
        var taskItem = await _taskItemRepository.FindAsync(x => x.Id == id);
        if (taskItem is null)
        {
            _logger.LogInformation("TaskItemAppService - GetTaskItemAsync: {Message} by User: {UserId}", "TaskItem not found", _currentUser.Id);
            throw new UserFriendlyException("TaskItem not found", "404");
        }
        return taskItem;
    }
    #endregion
}