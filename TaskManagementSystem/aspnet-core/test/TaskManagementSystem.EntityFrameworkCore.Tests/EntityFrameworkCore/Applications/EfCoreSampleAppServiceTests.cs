using TaskManagementSystem.Samples;
using Xunit;

namespace TaskManagementSystem.EntityFrameworkCore.Applications;

[Collection(TaskManagementSystemTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<TaskManagementSystemEntityFrameworkCoreTestModule>
{

}
