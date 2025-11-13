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
using TaskManagementSystem.TaskPriorities;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace TaskManagementSystem.AppServices.TaskPriorities;

public class TaskPriorityAppService : ApplicationService, ITaskPriorityAppService
{
    private readonly IRepository<TaskPriority, Guid> _taskPriorityRepository;
    private readonly ILogger<TaskPriorityAppService> _logger;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUpdateTaskPriorityDto> _validator;

    public TaskPriorityAppService(IRepository<TaskPriority, Guid> taskPriorityRepository,
        ILogger<TaskPriorityAppService> logger,
        ICurrentUser currentUser,
        IMapper mapper,
        IValidator<CreateUpdateTaskPriorityDto> validator)
    {
        _taskPriorityRepository = taskPriorityRepository;
        _logger = logger;
        _currentUser = currentUser;
        _mapper = mapper;
        _validator = validator;
    }

    #region Public Methods

    /// <summary>
    /// Create a new TaskPriority
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskPriorityResponseDto>> CreateAsync(CreateUpdateTaskPriorityDto input)
    {
        try
        {
            _logger.LogInformation("TaskPriorityAppService - CreateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var taskPriority = _mapper.Map<CreateUpdateTaskPriorityDto, TaskPriority>(input);

            await ValidateInput(input);

            await _taskPriorityRepository.InsertAsync(taskPriority);

            var taskPriorityDto = _mapper.Map<TaskPriority, TaskPriorityDto>(taskPriority);
            _logger.LogInformation("TaskPriorityAppService - CreateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<TaskPriorityResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new TaskPriorityResponseDto
                {
                    Id = taskPriorityDto.Id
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
            _logger.LogError(ex, "TaskPriorityAppService - CreateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Update an existing TaskPriority
    /// </summary>
    /// <param name="id"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskPriorityResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateTaskPriorityDto input)
    {
        try
        {
            _logger.LogInformation("TaskPriorityAppService - UpdateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var taskPriority = await GetTaskPriorityAsync(id);
            await ValidateInput(input, id);

            _mapper.Map(input, taskPriority);

            var taskPriorityDto = _mapper.Map<TaskPriorityDto>(taskPriority);

            await _taskPriorityRepository.UpdateAsync(taskPriority);

            _logger.LogInformation("TaskPriorityAppService - UpdateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<TaskPriorityResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new TaskPriorityResponseDto
                {
                    Id = taskPriorityDto.Id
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
            _logger.LogError(ex, "TaskPriorityAppService - UpdateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a list of TaskPriorities
    /// </summary>
    /// <param name="input"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<PagedResultDto<TaskPriorityDto>>> GetListAsync(PagedAndSortedResultRequestDto input, TaskPriorityFilter filter)
    {
        try
        {
            _logger.LogInformation("TaskPriorityAppService - GetListAsync: Started by User: {UserId}", _currentUser?.Id);

            if (input.Sorting.IsNullOrWhiteSpace())
            {
                input.Sorting = "Level";
            }

            filter.SearchKeyword = filter.SearchKeyword?.Trim()?.ToLower();

            var taskPriorities = await _taskPriorityRepository.GetQueryableAsync();

            var query = (from tp in taskPriorities
                         select new TaskPriorityDto
                         {
                             Id = tp.Id,
                             Name = tp.Name,
                             Color = tp.Color,
                             Level = tp.Level,
                         })
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.SearchKeyword), x =>
                                                        x.Name.ToLower().Contains(filter.SearchKeyword)
                                                        );

            var dtos = await AsyncExecuter.ToListAsync(query
                .OrderBy(input.Sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

            var totalCount = await query.CountAsync();

            _logger.LogInformation("TaskPriorityAppService - GetListAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser?.Id);

            var result = new PagedResultDto<TaskPriorityDto>(totalCount, dtos);
            return new ResponseDataDto<PagedResultDto<TaskPriorityDto>>()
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
            _logger.LogError(ex, "TaskPriorityAppService - GetListAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a TaskPriority by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskPriorityDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("TaskPriorityAppService - GetAsync: Started by User: {UserId}", _currentUser.Id);

            var taskPriority = await GetTaskPriorityAsync(id);
            var response = _mapper.Map<TaskPriority, TaskPriorityDto>(taskPriority);

            _logger.LogInformation("TaskPriorityAppService - GetAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser.Id);

            return new ResponseDataDto<TaskPriorityDto>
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
            _logger.LogError(ex, "TaskPriorityAppService - GetAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Delete a TaskPriority by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<TaskPriorityResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("TaskPriorityAppService - DeleteAsync: Started by User: {UserId}", _currentUser.Id);

            await GetTaskPriorityAsync(id);
            await _taskPriorityRepository.DeleteAsync(id);
            _logger.LogInformation("TaskPriorityAppService - DeleteAsync: {message} by User: {UserId}", CommonMessageConsts.DataDeletedSuccessfully, _currentUser.Id);

            var response = new ResponseDataDto<TaskPriorityResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataDeletedSuccessfully,
                Data = new TaskPriorityResponseDto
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
            _logger.LogError(ex, "TaskPriorityAppService - DeleteAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    #endregion

    #region Private Method
    /// <summary>
    /// Validate the input for creating and updating a task priority
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task ValidateInput(CreateUpdateTaskPriorityDto input, Guid? id = null)
    {
        input.Name = input.Name?.Trim();

        if (await _taskPriorityRepository.AnyAsync(x => x.Name == input.Name && x.Id != id))
        {
            _logger.LogInformation("TaskPriorityAppService - ValidateInput: {Message} by User: {userId}", ErrorConsts.UniqueNameRequired, _currentUser?.Id);
            throw new UserFriendlyException(ErrorConsts.UniqueNameRequired, "400");
        }
    }

    /// <summary>
    /// Retrieves the TaskPriority by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private async Task<TaskPriority> GetTaskPriorityAsync(Guid id)
    {
        var taskPriority = await _taskPriorityRepository.FindAsync(x => x.Id == id);
        if (taskPriority is null)
        {
            _logger.LogInformation("TaskPriorityAppService - GetTaskPriorityAsync: {Message} by User: {UserId}", "TaskPriority not found", _currentUser.Id);
            throw new UserFriendlyException("TaskPriority not found", "404");
        }
        return taskPriority;
    }
    #endregion
}