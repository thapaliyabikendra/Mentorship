using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Entities;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace TaskManagementSystem.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class TaskManagementSystemDbContext :
    AbpDbContext<TaskManagementSystemDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<TaskStatus> TaskStatuses { get; set; }
    public DbSet<TaskPriority> TaskPriorities { get; set; }
    public DbSet<Comment> Comments { get; set; }

    public TaskManagementSystemDbContext(DbContextOptions<TaskManagementSystemDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(TaskManagementSystemConsts.DbTablePrefix + "YourEntities", TaskManagementSystemConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        builder.Entity<Project>(b =>
        {
            b.ToTable("Projects");
            b.HasKey(p => p.Id);
            b.Property(p => p.Name).IsRequired(true).HasMaxLength(200);
            b.Property(p => p.Description).HasMaxLength(1000);
            b.Property(p => p.StartDate).IsRequired(true);
            b.Property(p => p.Owner).IsRequired(true).HasMaxLength(100);
        });

        builder.Entity<TaskItem>(b =>
        {
            b.ToTable("Tasks");
            b.HasKey(t => t.Id);
            b.Property(t => t.Title).IsRequired(true).HasMaxLength(300);
            b.Property(t => t.Description).HasMaxLength(2000);
            b.Property(t => t.ProjectId).IsRequired(true);
            b.Property(t => t.AssignedTo).IsRequired(true);
            b.Property(t => t.Status).IsRequired(true).HasMaxLength(50);
            b.Property(t => t.Priority).IsRequired(true).HasMaxLength(50);

            b.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId).IsRequired(true);

            b.HasIndex(t => t.ProjectId);
            b.HasIndex(t => t.AssignedTo);
            b.HasIndex(t => t.Status);
        });

        builder.Entity<TaskStatus>(b =>
        {
            b.ToTable("TaskStatuses");
            b.HasKey(ts => ts.Id);
            b.Property(ts => ts.Name).IsRequired(true).HasMaxLength(100);
            b.Property(ts => ts.Color).IsRequired(true).HasMaxLength(20);
            b.Property(ts => ts.Order).IsRequired(true);
        });

        builder.Entity<TaskPriority>(b =>
        {
            b.ToTable("TaskPriorities");
            b.HasKey(tp => tp.Id);
            b.Property(tp => tp.Name).IsRequired(true).HasMaxLength(100);
            b.Property(tp => tp.Color).IsRequired(true).HasMaxLength(20);
            b.Property(tp => tp.Level).IsRequired(true);
        });

        builder.Entity<Comment>(b =>
        {
            b.ToTable("Comments");
            b.HasKey(c => c.Id);
            b.Property(c => c.TaskId).IsRequired(true);
            b.Property(c => c.Content).IsRequired(true).HasMaxLength(2000);
            b.Property(c => c.AuthorId).IsRequired(true);

            b.HasOne<TaskItem>().WithMany().HasForeignKey(c => c.TaskId).IsRequired(true);

            b.HasIndex(c => c.TaskId);
            b.HasIndex(c => c.AuthorId);
        });
    }
}
