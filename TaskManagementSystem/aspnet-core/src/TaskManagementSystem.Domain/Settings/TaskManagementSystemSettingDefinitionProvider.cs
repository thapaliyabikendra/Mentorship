using Volo.Abp.Settings;

namespace TaskManagementSystem.Settings;

public class TaskManagementSystemSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TaskManagementSystemSettings.MySetting1));
    }
}
