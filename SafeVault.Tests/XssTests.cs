using SafeVault.Api.Security;

namespace SafeVault.Tests;

public class XssTests
{
    [Fact]
    public void Encoder_EncodesScriptTags()
    {
        var encoder = new OutputEncoder();
        var safe = encoder.Encode("<script>alert('xss')</script>");

        Assert.DoesNotContain("<script>", safe, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("&lt;script&gt;", safe);
    }
}
