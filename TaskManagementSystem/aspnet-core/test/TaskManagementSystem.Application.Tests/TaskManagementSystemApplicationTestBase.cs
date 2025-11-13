using Volo.Abp.Modularity;

namespace TaskManagementSystem;

public abstract class TaskManagementSystemApplicationTestBase<TStartupModule> : TaskManagementSystemTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
