using AutoMapper;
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
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;
using FluentValidation;

namespace TaskManagementSystem.TaskStatuses;

public class TaskStatusAppService : ApplicationService, ITaskStatusAppService
{
    private readonly IRepository<Entities.TaskStatus, Guid> _taskStatusRepository;
    private readonly ILogger<TaskStatusAppService> _logger;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUpdateTaskStatusDto> _validator;

    public TaskStatusAppService(IRepository<Entities.TaskStatus, Guid> taskStatusRepository,
        ILogger<TaskStatusAppService> logger,
        ICurrentUser currentUser,
        IMapper mapper,
        IValidator<CreateUpdateTaskStatusDto> validator)
    {
        _taskStatusRepository = taskStatusRepository;
        _logger = logger;
        _currentUser = currentUser;
        _mapper = mapper;
        _validator = validator;
    }

    #region Public Methods

    /// <summary>
    /// Create a new TaskStatus
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskStatusResponseDto>> CreateAsync(CreateUpdateTaskStatusDto input)
    {
        try
        {
            _logger.LogInformation("TaskStatusAppService - CreateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var taskStatus = _mapper.Map<CreateUpdateTaskStatusDto, Entities.TaskStatus>(input);

            await ValidateInput(input);

            await _taskStatusRepository.InsertAsync(taskStatus);

            var taskStatusDto = _mapper.Map<Entities.TaskStatus, TaskStatusDto>(taskStatus);
            _logger.LogInformation("TaskStatusAppService - CreateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<TaskStatusResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new TaskStatusResponseDto
                {
                    Id = taskStatusDto.Id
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
            _logger.LogError(ex, "TaskStatusAppService - CreateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Update an existing TaskStatus
    /// </summary>
    /// <param name="id"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskStatusResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateTaskStatusDto input)
    {
        try
        {
            _logger.LogInformation("TaskStatusAppService - UpdateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var taskStatus = await GetTaskStatusAsync(id);
            await ValidateInput(input, id);

            _mapper.Map(input, taskStatus);

            var taskStatusDto = _mapper.Map<TaskStatusDto>(taskStatus);

            await _taskStatusRepository.UpdateAsync(taskStatus);

            _logger.LogInformation("TaskStatusAppService - UpdateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<TaskStatusResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new TaskStatusResponseDto
                {
                    Id = taskStatusDto.Id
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
            _logger.LogError(ex, "TaskStatusAppService - UpdateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a list of TaskStatuses
    /// </summary>
    /// <param name="input"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<PagedResultDto<TaskStatusDto>>> GetListAsync(PagedAndSortedResultRequestDto input, TaskStatusFilter filter)
    {
        try
        {
            _logger.LogInformation("TaskStatusAppService - GetListAsync: Started by User: {UserId}", _currentUser?.Id);

            if (input.Sorting.IsNullOrWhiteSpace())
            {
                input.Sorting = "Order";
            }

            filter.SearchKeyword = filter.SearchKeyword?.Trim()?.ToLower();

            var taskStatuses = await _taskStatusRepository.GetQueryableAsync();

            var query = (from ts in taskStatuses
                         select new TaskStatusDto
                         {
                             Id = ts.Id,
                             Name = ts.Name,
                             Color = ts.Color,
                             Order = ts.Order,
                         })
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.SearchKeyword), x =>
                                                        x.Name.ToLower().Contains(filter.SearchKeyword)
                                                        );

            var dtos = await AsyncExecuter.ToListAsync(query
                .OrderBy(input.Sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

            var totalCount = await query.CountAsync();

            _logger.LogInformation("TaskStatusAppService - GetListAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser?.Id);

            var result = new PagedResultDto<TaskStatusDto>(totalCount, dtos);
            return new ResponseDataDto<PagedResultDto<TaskStatusDto>>()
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
            _logger.LogError(ex, "TaskStatusAppService - GetListAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a TaskStatus by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskStatusDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("TaskStatusAppService - GetAsync: Started by User: {UserId}", _currentUser.Id);

            var taskStatus = await GetTaskStatusAsync(id);
            var response = _mapper.Map<Entities.TaskStatus, TaskStatusDto>(taskStatus);

            _logger.LogInformation("TaskStatusAppService - GetAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser.Id);

            return new ResponseDataDto<TaskStatusDto>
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
            _logger.LogError(ex, "TaskStatusAppService - GetAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Delete a TaskStatus by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskStatusResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("TaskStatusAppService - DeleteAsync: Started by User: {UserId}", _currentUser.Id);

            await GetTaskStatusAsync(id);
            await _taskStatusRepository.DeleteAsync(id);
            _logger.LogInformation("TaskStatusAppService - DeleteAsync: {message} by User: {UserId}", CommonMessageConsts.DataDeletedSuccessfully, _currentUser.Id);

            var response = new ResponseDataDto<TaskStatusResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataDeletedSuccessfully,
                Data = new TaskStatusResponseDto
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
            _logger.LogError(ex, "TaskStatusAppService - DeleteAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    #endregion

    #region Private Method
    /// <summary>
    /// Validate the input for creating and updating a task status
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task ValidateInput(CreateUpdateTaskStatusDto input, Guid? id = null)
    {
        input.Name = input.Name?.Trim();

        if (await _taskStatusRepository.AnyAsync(x => x.Name == input.Name && x.Id != id))
        {
            _logger.LogInformation("TaskStatusAppService - ValidateInput: {Message} by User: {userId}", ErrorConsts.UniqueNameRequired, _currentUser?.Id);
            throw new UserFriendlyException(ErrorConsts.UniqueNameRequired, "400");
        }
    }

    /// <summary>
    /// Retrieves the TaskStatus by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private async Task<Entities.TaskStatus> GetTaskStatusAsync(Guid id)
    {
        var taskStatus = await _taskStatusRepository.FindAsync(x => x.Id == id);
        if (taskStatus is null)
        {
            _logger.LogInformation("TaskStatusAppService - GetTaskStatusAsync: {Message} by User: {UserId}", "TaskStatus not found", _currentUser.Id);
            throw new UserFriendlyException("TaskStatus not found", "404");
        }
        return taskStatus;
    }
    #endregion
}