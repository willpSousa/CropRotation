using CropRotation.Domain.Exceptions;
using CropRotation.Domain.ValueObjects;
using FluentAssertions;

namespace CropRotation.Tests.Unit.ValueObjects;

public class RotationKeyTests
{
    [Fact]
    public void Of_ValidIds_Creates()
    {
        var key = RotationKey.Of(1, 2);
        key.CropYear1Id.Should().Be(1);
        key.CropYear2Id.Should().Be(2);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, 1)]
    public void Of_NonPositiveIds_ThrowsDomainException(int id1, int id2)
    {
        var act = () => RotationKey.Of(id1, id2);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void IsMonoculture_SameIds_True() => RotationKey.Of(1, 1).IsMonoculture.Should().BeTrue();

    [Fact]
    public void IsMonoculture_DifferentIds_False() => RotationKey.Of(1, 2).IsMonoculture.Should().BeFalse();

    [Fact]
    public void Reverse_SwapsIds()
    {
        var key = RotationKey.Of(1, 2).Reverse();
        key.CropYear1Id.Should().Be(2);
        key.CropYear2Id.Should().Be(1);
    }

    [Fact]
    public void Equality_SameIds_AreEqual() => RotationKey.Of(1, 2).Should().Be(RotationKey.Of(1, 2));

    [Fact]
    public void Equality_ReversedKeys_AreNotEqual() => RotationKey.Of(1, 2).Should().NotBe(RotationKey.Of(2, 1));
}
