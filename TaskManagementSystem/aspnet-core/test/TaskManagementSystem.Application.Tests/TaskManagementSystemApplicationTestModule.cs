using Volo.Abp.Modularity;

namespace TaskManagementSystem;

[DependsOn(
    typeof(TaskManagementSystemApplicationModule),
    typeof(TaskManagementSystemDomainTestModule)
)]
public class TaskManagementSystemApplicationTestModule : AbpModule
{

}
