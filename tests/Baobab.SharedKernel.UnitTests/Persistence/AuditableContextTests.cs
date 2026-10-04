using Baobab.SharedKernel.Application.Abstractions.Services;
using Baobab.SharedKernel.Domain.Primitives;
using Baobab.SharedKernel.Persistence.Audits;
using Baobab.SharedKernel.Persistence.Audits.Contexts;
using Baobab.SharedKernel.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Baobab.SharedKernel.UnitTests.Persistence;

public class AuditableContextTests
{
    private sealed class Widget : EntityExtra
    {
        private Widget() { }
        public Widget(Guid id, string name) : base(id) => Name = name;

        public string Name { get; private set; } = default!;

        public void Rename(string name) => Name = name;
    }

    private sealed class WidgetContext(DbContextOptions options, ICurrentUserService currentUserService)
        : AuditableContext<WidgetContext>(options, currentUserService, NullLogger<WidgetContext>.Instance)
    {
        public DbSet<Widget> Widgets => Set<Widget>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Audit>().HasKey(a => a.Id);
            modelBuilder.Entity<Widget>(builder =>
            {
                builder.HasKey(w => w.Id);
                EntityExtraConfiguration<Widget>.Configure(builder);
            });
        }
    }

    private sealed class FakeCurrentUserService(Guid userId) : ICurrentUserService
    {
        public Guid UserId => userId;
        public List<KeyValuePair<string, string>> Claims => [];
        public string? UserName => null;
        public string? UserRegionId => null;
        public string? IpAddress => null;
        public string? UserAgent => null;
        public string? TraceIdentifier => null;
        public string? Channel => null;
        public string? DeviceId => null;
        public string? AppVersion => null;
        public string? DeviceVersion => null;
        public string? BearerToken => null;
        public bool IsInRole(string role) => false;
        public bool IsInAnyRole(List<string> role) => false;
        public bool IsInZone(string zone) => false;
        public List<string> UserZones() => [];
        public string Role() => string.Empty;
    }

    private static WidgetContext CreateContext(Guid userId) =>
        new(new DbContextOptionsBuilder().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options,
            new FakeCurrentUserService(userId));

    [Fact]
    public async Task Saving_a_new_entity_sets_its_creation_audit_fields()
    {
        var userId = Guid.CreateVersion7();
        await using var context = CreateContext(userId);
        var widget = new Widget(Guid.CreateVersion7(), "first");

        context.Widgets.Add(widget);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(userId, (Guid)widget.CreatedUserId);
        Assert.NotEqual(DateTime.MinValue, widget.CreatedAtUtc);
        Assert.True(widget.IsActive);
        Assert.Null(widget.LastModifiedUserId);
    }

    [Fact]
    public async Task Saving_a_modified_entity_sets_its_modification_audit_fields()
    {
        var userId = Guid.CreateVersion7();
        await using var context = CreateContext(userId);
        var widget = new Widget(Guid.CreateVersion7(), "first");
        context.Widgets.Add(widget);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        widget.Rename("second");
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(userId, (Guid)widget.LastModifiedUserId!);
        Assert.NotNull(widget.LastModifiedAtUtc);
    }
}
