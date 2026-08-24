using System.Text.Encodings.Web;

namespace SafeVault.Api.Security;

public class OutputEncoder
{
    public string Encode(string value) => HtmlEncoder.Default.Encode(value);
}
