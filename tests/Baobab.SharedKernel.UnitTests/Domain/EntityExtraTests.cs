using System.Reflection;
using Baobab.SharedKernel.Domain.Primitives;

namespace Baobab.SharedKernel.UnitTests.Domain;

public class EntityExtraTests
{
    [Theory]
    [InlineData(nameof(EntityExtra.CreatedUserId))]
    [InlineData(nameof(EntityExtra.CreatedAtUtc))]
    [InlineData(nameof(EntityExtra.LastModifiedUserId))]
    [InlineData(nameof(EntityExtra.LastModifiedAtUtc))]
    [InlineData(nameof(EntityExtra.IsActive))]
    public void Audit_fields_cannot_be_set_from_outside_the_entity(string propertyName)
    {
        var setter = typeof(EntityExtra).GetProperty(propertyName)!.SetMethod;

        Assert.NotNull(setter);
        Assert.False(setter.IsPublic || setter.IsAssembly || setter.IsFamilyOrAssembly);
    }

    [Fact]
    public void Activate_and_Deactivate_toggle_IsActive()
    {
        var entity = new EntityExtra();

        entity.Activate();
        Assert.True(entity.IsActive);

        entity.Deactivate();
        Assert.False(entity.IsActive);
    }
}
