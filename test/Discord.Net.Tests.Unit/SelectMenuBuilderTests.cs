using System;
using Xunit;

namespace Discord;

public class SelectMenuBuilderTests
{
    [Fact]
    public void MinValuesShouldRejectNegativeValues()
    {
        var builder = new SelectMenuBuilder();
        Assert.Throws<ArgumentException>(() => builder.MinValues = -1);
    }

    [Fact]
    public void MaxValuesShouldRejectNegativeValues()
    {
        var builder = new SelectMenuBuilder();
        Assert.Throws<ArgumentException>(() => builder.MaxValues = -1);
    }

    [Fact]
    public void MinValuesShouldAcceptZero()
    {
        var builder = new SelectMenuBuilder();
        builder.MinValues = 0;
        Assert.Equal(0, builder.MinValues);
    }

    [Fact]
    public void MinValuesShouldRejectValuesAboveLimit()
    {
        var builder = new SelectMenuBuilder();
        Assert.Throws<ArgumentException>(() => builder.MinValues = SelectMenuBuilder.MaxValuesCount + 1);
    }

    [Fact]
    public void MaxValuesShouldRejectValuesAboveLimit()
    {
        var builder = new SelectMenuBuilder();
        Assert.Throws<ArgumentException>(() => builder.MaxValues = SelectMenuBuilder.MaxValuesCount + 1);
    }
}
