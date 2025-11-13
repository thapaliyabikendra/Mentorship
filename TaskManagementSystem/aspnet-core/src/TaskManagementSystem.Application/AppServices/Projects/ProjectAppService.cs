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
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace TaskManagementSystem.Projects;

public class ProjectAppService : ApplicationService, IProjectAppService
{
    private readonly IRepository<Project, Guid> _projectRepository;
    private readonly ILogger<ProjectAppService> _logger;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUpdateProjectDto> _validator;

    public ProjectAppService(IRepository<Project, Guid> projectRepository,
        ILogger<ProjectAppService> logger,
        ICurrentUser currentUser,
        IMapper mapper,
        IValidator<CreateUpdateProjectDto> validator)
    {
        _projectRepository = projectRepository;
        _logger = logger;
        _currentUser = currentUser;
        _mapper = mapper;
        _validator = validator;
    }

    #region Public Methods

    /// <summary>
    /// Create a new Project
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<ProjectResponseDto>> CreateAsync(CreateUpdateProjectDto input)
    {
        try
        {
            _logger.LogInformation("ProjectAppService - CreateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var project = _mapper.Map<CreateUpdateProjectDto, Project>(input);

            await ValidateInput(input);

            await _projectRepository.InsertAsync(project);

            var projectDto = _mapper.Map<Project, ProjectDto>(project);
            _logger.LogInformation("ProjectAppService - CreateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<ProjectResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new ProjectResponseDto
                {
                    Id = projectDto.Id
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
            _logger.LogError(ex, "ProjectAppService - CreateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Update an existing Project
    /// </summary>
    /// <param name="id"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<ProjectResponseDto>> UpdateAsync([Required(ErrorMessage = "Id is required.")] Guid id, CreateUpdateProjectDto input)
    {
        try
        {
            _logger.LogInformation("ProjectAppService - UpdateAsync: Started by User: {UserId}", _currentUser?.Id);

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(input);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new UserFriendlyException(errors, "400");
            }

            var project = await GetProjectAsync(id);
            await ValidateInput(input, id);

            _mapper.Map(input, project);

            var projectDto = _mapper.Map<ProjectDto>(project);

            await _projectRepository.UpdateAsync(project);

            _logger.LogInformation("ProjectAppService - UpdateAsync: {Message} by User: {UserId}", CommonMessageConsts.DataSavedSuccessfully, _currentUser?.Id);

            var response = new ResponseDataDto<ProjectResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataSavedSuccessfully,
                Data = new ProjectResponseDto
                {
                    Id = projectDto.Id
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
            _logger.LogError(ex, "ProjectAppService - UpdateAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a list of Projects
    /// </summary>
    /// <param name="input"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<PagedResultDto<ProjectDto>>> GetListAsync(PagedAndSortedResultRequestDto input, ProjectFilter filter)
    {
        try
        {
            _logger.LogInformation("ProjectAppService - GetListAsync: Started by User: {UserId}", _currentUser?.Id);

            if (input.Sorting.IsNullOrWhiteSpace())
            {
                input.Sorting = "Name";
            }

            filter.SearchKeyword = filter.SearchKeyword?.Trim()?.ToLower();

            var projects = await _projectRepository.GetQueryableAsync();

            var query = (from p in projects
                         select new ProjectDto
                         {
                             Id = p.Id,
                             Name = p.Name,
                             Description = p.Description,
                             StartDate = p.StartDate,
                             EndDate = p.EndDate,
                             Owner = p.Owner,
                         })
                        .WhereIf(!string.IsNullOrWhiteSpace(filter.SearchKeyword), x =>
                                                        x.Name.ToLower().Contains(filter.SearchKeyword) ||
                                                        x.Description != null && x.Description.ToLower().Contains(filter.SearchKeyword) ||
                                                        x.Owner.ToLower().Contains(filter.SearchKeyword)
                                                        );

            var dtos = await AsyncExecuter.ToListAsync(query
                .OrderBy(input.Sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

            var totalCount = await query.CountAsync();

            _logger.LogInformation("ProjectAppService - GetListAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser?.Id);

            var result = new PagedResultDto<ProjectDto>(totalCount, dtos);
            return new ResponseDataDto<PagedResultDto<ProjectDto>>()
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
            _logger.LogError(ex, "ProjectAppService - GetListAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser?.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, ErrorConsts.InternalServerError);
        }
    }

    /// <summary>
    /// Get a Project by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<ProjectDto>> GetAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("ProjectAppService - GetAsync: Started by User: {UserId}", _currentUser.Id);

            var project = await GetProjectAsync(id);
            var response = _mapper.Map<Project, ProjectDto>(project);

            _logger.LogInformation("ProjectAppService - GetAsync: {Message} by User: {UserId}", CommonMessageConsts.DataRetrievedSuccessfully, _currentUser.Id);

            return new ResponseDataDto<ProjectDto>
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
            _logger.LogError(ex, "ProjectAppService - GetAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    /// <summary>
    /// Delete a Project by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="UserFriendlyException"></exception>
    public async Task<ResponseDataDto<ProjectResponseDto>> DeleteAsync([Required(ErrorMessage = "Id is required.")] Guid id)
    {
        try
        {
            _logger.LogInformation("ProjectAppService - DeleteAsync: Started by User: {UserId}", _currentUser.Id);

            await GetProjectAsync(id);
            await _projectRepository.DeleteAsync(id);
            _logger.LogInformation("ProjectAppService - DeleteAsync: {message} by User: {UserId}", CommonMessageConsts.DataDeletedSuccessfully, _currentUser.Id);

            var response = new ResponseDataDto<ProjectResponseDto>
            {
                Code = 200,
                Success = true,
                Message = CommonMessageConsts.DataDeletedSuccessfully,
                Data = new ProjectResponseDto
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
            _logger.LogError(ex, "ProjectAppService - DeleteAsync: Requested by User: {UserId}, Error: {ErrorMessage}", _currentUser.Id, ErrorConsts.ServerError);
            throw new UserFriendlyException(ErrorConsts.ServerError, "500");
        }
    }

    #endregion

    #region Private Method
    /// <summary>
    /// Validate the input for creating and updating a project
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task ValidateInput(CreateUpdateProjectDto input, Guid? id = null)
    {
        input.Name = input.Name?.Trim();

        if (await _projectRepository.AnyAsync(x => x.Name == input.Name && x.Id != id))
        {
            _logger.LogInformation("ProjectAppService - ValidateInput: {Message} by User: {userId}", ErrorConsts.UniqueNameRequired, _currentUser?.Id);
            throw new UserFriendlyException(ErrorConsts.UniqueNameRequired, "400");
        }
    }

    /// <summary>
    /// Retrieves the Project by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private async Task<Project> GetProjectAsync(Guid id)
    {
        var project = await _projectRepository.FindAsync(x => x.Id == id);
        if (project is null)
        {
            _logger.LogInformation("ProjectAppService - GetProjectAsync: {Message} by User: {UserId}", "Project not found", _currentUser.Id);
            throw new UserFriendlyException("Project not found", "404");
        }
        return project;
    }
    #endregion
}