using System.Collections.Generic;
using Xunit;

namespace Discord;

public class ChannelPermissionTests
{
    [Fact]
    public void OverwriteAllowListShouldContainAdministrator()
    {
        var permissions = new OverwritePermissions(1UL << 3, 0);
        var allowList = permissions.ToAllowList();

        Assert.Contains(ChannelPermission.Administrator, allowList);
        Assert.Equal(1UL << 3, (ulong)ChannelPermission.Administrator);
    }

    [Fact]
    public void OverwriteDenyListShouldContainAdministrator()
    {
        var permissions = new OverwritePermissions(0, 1UL << 3);
        var denyList = permissions.ToDenyList();

        Assert.Contains(ChannelPermission.Administrator, denyList);
    }
}
