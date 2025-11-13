using Volo.Abp.Modularity;

namespace TaskManagementSystem;

[DependsOn(
    typeof(TaskManagementSystemDomainModule),
    typeof(TaskManagementSystemTestBaseModule)
)]
public class TaskManagementSystemDomainTestModule : AbpModule
{

}
