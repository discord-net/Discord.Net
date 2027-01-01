using System;
using Xunit;

namespace Discord;

public class ButtonBuilderTests
{
    private const string UrlPrefix = "https://example.com/";

    private static string CreateUrl(int length)
        => UrlPrefix + new string('a', length - UrlPrefix.Length);

    [Fact]
    public void UrlShouldAcceptValueAtLimit()
    {
        var url = CreateUrl(ButtonBuilder.MaxButtonUrlLength);
        var button = ButtonBuilder.CreateLinkButton("label", url).Build();
        Assert.Equal(url, button.Url);
    }

    [Fact]
    public void UrlShouldRejectValueAboveLimit()
    {
        var url = CreateUrl(ButtonBuilder.MaxButtonUrlLength + 1);
        Assert.Throws<ArgumentException>(() => new ButtonBuilder().Url = url);
        Assert.Throws<ArgumentException>(() => new ButtonBuilder().WithUrl(url));
        Assert.Throws<ArgumentException>(() => ButtonBuilder.CreateLinkButton("label", url).Build());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void UrlShouldAcceptNullOrEmptyOnNonLinkButton(string url)
    {
        var button = new ButtonBuilder("label", "custom-id", url: url).Build();
        Assert.Equal(url, button.Url);
    }
}
