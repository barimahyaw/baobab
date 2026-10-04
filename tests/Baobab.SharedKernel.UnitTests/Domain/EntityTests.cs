using Baobab.SharedKernel.Domain.Primitives;

namespace Baobab.SharedKernel.UnitTests.Domain;

public class EntityTests
{
    private sealed class Order : Entity
    {
        public Order() { }
        public Order(Guid id) : base(id) { }
    }

    private sealed class Invoice(Guid id) : Entity(id)
    {
    }

    [Fact]
    public void Entities_of_the_same_type_with_the_same_id_are_equal()
    {
        var id = Guid.CreateVersion7();
        var left = new Order(id);
        var right = new Order(id);

        Assert.True(left.Equals(right));
        Assert.True(left.Equals((object)right));
        Assert.True(left == right);
        Assert.False(left != right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void Entities_with_different_ids_are_not_equal()
    {
        var left = new Order(Guid.CreateVersion7());
        var right = new Order(Guid.CreateVersion7());

        Assert.False(left.Equals(right));
        Assert.False(left == right);
        Assert.True(left != right);
    }

    [Fact]
    public void Entities_of_different_types_with_the_same_id_are_not_equal()
    {
        var id = Guid.CreateVersion7();

        Assert.False(new Order(id).Equals(new Invoice(id)));
        Assert.False(new Order(id) == new Invoice(id));
    }

    [Fact]
    public void Transient_entities_are_only_equal_to_themselves()
    {
        var left = new Order();
        var right = new Order();

        Assert.False(left.Equals(right));
        Assert.False(left == right);
        Assert.True(left.Equals(left));
#pragma warning disable CS1718 // Comparison made to same variable
        Assert.True(left == left);
#pragma warning restore CS1718
    }

    [Fact]
    public void Null_comparisons_are_handled()
    {
        var order = new Order(Guid.CreateVersion7());
        Order? none = null;

        Assert.False(order.Equals(null));
        Assert.False(order == none);
        Assert.False(none == order);
        Assert.True(none == null);
    }

    [Fact]
    public void Entities_can_be_used_as_hash_set_keys()
    {
        var id = Guid.CreateVersion7();
        var set = new HashSet<Order> { new(id), new(id), new(Guid.CreateVersion7()) };

        Assert.Equal(2, set.Count);
    }
}
