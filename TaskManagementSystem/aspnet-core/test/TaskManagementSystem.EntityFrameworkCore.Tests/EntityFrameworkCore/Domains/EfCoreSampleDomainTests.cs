using TaskManagementSystem.Samples;
using Xunit;

namespace TaskManagementSystem.EntityFrameworkCore.Domains;

[Collection(TaskManagementSystemTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<TaskManagementSystemEntityFrameworkCoreTestModule>
{

}
