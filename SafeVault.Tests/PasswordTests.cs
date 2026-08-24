using SafeVault.Api.Security;

namespace SafeVault.Tests;

public class PasswordTests
{
    [Fact]
    public void PasswordService_HashesAndVerifiesPassword()
    {
        var service = new PasswordService();
        var password = "A-secure-password-123";

        var hash = service.HashPassword(password);

        Assert.NotEqual(password, hash);
        Assert.True(service.VerifyPassword(password, hash));
        Assert.False(service.VerifyPassword("wrong-password", hash));
    }
}
