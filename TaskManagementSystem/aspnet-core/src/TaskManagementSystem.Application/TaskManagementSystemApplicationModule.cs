using FluentValidation;
using TaskManagementSystem.Projects;
using TaskManagementSystem.TaskPriorities;
using TaskManagementSystem.Tasks;
using TaskManagementSystem.TaskStatuses;
using Volo.Abp.Account;
using Volo.Abp.AutoMapper;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;

namespace TaskManagementSystem;

[DependsOn(
    typeof(TaskManagementSystemDomainModule),
    typeof(AbpAccountApplicationModule),
    typeof(TaskManagementSystemApplicationContractsModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule)
    )]
public class TaskManagementSystemApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<TaskManagementSystemApplicationModule>();
        });
        context.Services.AddValidatorsFromAssemblyContaining<CreateUpdateTaskStatusDtoValidator>();
        context.Services.AddValidatorsFromAssemblyContaining<CreateUpdateProjectDtoValidator>();
        context.Services.AddValidatorsFromAssemblyContaining<CreateUpdateTaskPriorityDtoValidator>();
        context.Services.AddValidatorsFromAssemblyContaining<CreateUpdateTaskItemDtoValidator>();
    }
}
