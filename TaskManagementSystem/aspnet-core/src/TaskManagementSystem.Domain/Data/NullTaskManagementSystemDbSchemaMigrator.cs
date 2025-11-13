using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace TaskManagementSystem.Data;

/* This is used if database provider does't define
 * ITaskManagementSystemDbSchemaMigrator implementation.
 */
public class NullTaskManagementSystemDbSchemaMigrator : ITaskManagementSystemDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
