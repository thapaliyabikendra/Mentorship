using Microsoft.Extensions.Localization;
using TaskManagementSystem.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace TaskManagementSystem;

[Dependency(ReplaceServices = true)]
public class TaskManagementSystemBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TaskManagementSystemResource> _localizer;

    public TaskManagementSystemBrandingProvider(IStringLocalizer<TaskManagementSystemResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
