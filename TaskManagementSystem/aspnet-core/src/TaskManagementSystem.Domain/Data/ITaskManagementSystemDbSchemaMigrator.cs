using System.Threading.Tasks;

namespace TaskManagementSystem.Data;

public interface ITaskManagementSystemDbSchemaMigrator
{
    Task MigrateAsync();
}
