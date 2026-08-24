using System.ComponentModel.DataAnnotations;
using SafeVault.Api.Models;

namespace SafeVault.Tests;

public class InputValidationTests
{
    [Fact]
    public void RegisterRequest_RejectsInvalidEmail()
    {
        var request = new RegisterRequest
        {
            Username = "valid_user",
            Email = "not-an-email",
            Password = "A-secure-password-123"
        };

        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true
        );

        Assert.False(valid);
    }

    [Fact]
    public void RegisterRequest_RejectsSuspiciousUsernameCharacters()
    {
        var request = new RegisterRequest
        {
            Username = "admin' OR 1=1 --",
            Email = "test@example.com",
            Password = "A-secure-password-123"
        };

        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true
        );

        Assert.False(valid);
    }
}
