using SafeVault.Api.Data;
using SafeVault.Api.Models;

namespace SafeVault.Tests;

public class SqlInjectionTests
{
    [Fact]
    public async Task Repository_TreatsSqlInjectionPayloadAsPlainText()
    {
        var dbPath = Path.Combine(
            Path.GetTempPath(),
            $"safevault-{Guid.NewGuid()}.db"
        );

        var repository = new SafeVaultRepository($"Data Source={dbPath}");

        try
        {
            await repository.InitializeAsync();

            await repository.CreateUserAsync(new SafeVaultUser
            {
                Username = "normaluser",
                Email = "normal@example.com",
                PasswordHash = "hash",
                Role = "User"
            });

            var result = await repository.GetUserByUsernameAsync("' OR 1=1 --");

            Assert.Null(result);
            Assert.NotNull(await repository.GetUserByUsernameAsync("normaluser"));
        }
        finally
        {
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
        }
    }
}
