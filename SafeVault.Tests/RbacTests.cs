using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SafeVault.Api.Controllers;

namespace SafeVault.Tests;

public class RbacTests
{
    [Fact]
    public void AdminEndpoint_RequiresAdminRole()
    {
        var method = typeof(VaultController).GetMethod(nameof(VaultController.AdminOnly));
        Assert.NotNull(method);

        var attribute = method!.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal("Admin", attribute!.Roles);
    }
}
