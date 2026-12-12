using LocalBuka.Domain.Entities;
using LocalBuka.Infrastructure.Services;
using Xunit;

public class PasswordTests
{
    [Fact]
    public void Hashes_and_verifies_password()
    {
        var service = new PasswordService();
        var user = new User { FullName = "Ada", Email = "ada@example.com" };

        user.PasswordHash = service.Hash(user, "Password123!");

        Assert.NotEqual("Password123!", user.PasswordHash);
        Assert.True(service.Verify(user, "Password123!"));
        Assert.False(service.Verify(user, "WrongPassword"));
    }
}
