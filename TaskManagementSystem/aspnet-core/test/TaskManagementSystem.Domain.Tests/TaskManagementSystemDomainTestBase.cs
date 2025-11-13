using Volo.Abp.Modularity;

namespace TaskManagementSystem;

/* Inherit from this class for your domain layer tests. */
public abstract class TaskManagementSystemDomainTestBase<TStartupModule> : TaskManagementSystemTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
