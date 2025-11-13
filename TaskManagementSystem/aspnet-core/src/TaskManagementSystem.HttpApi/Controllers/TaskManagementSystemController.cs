using TaskManagementSystem.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TaskManagementSystem.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TaskManagementSystemController : AbpControllerBase
{
    protected TaskManagementSystemController()
    {
        LocalizationResource = typeof(TaskManagementSystemResource);
    }
}
