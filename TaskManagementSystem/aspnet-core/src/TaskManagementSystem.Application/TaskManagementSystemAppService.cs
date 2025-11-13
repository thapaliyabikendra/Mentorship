using System;
using System.Collections.Generic;
using System.Text;
using TaskManagementSystem.Localization;
using Volo.Abp.Application.Services;

namespace TaskManagementSystem;

/* Inherit your application services from this class.
 */
public abstract class TaskManagementSystemAppService : ApplicationService
{
    protected TaskManagementSystemAppService()
    {
        LocalizationResource = typeof(TaskManagementSystemResource);
    }
}
