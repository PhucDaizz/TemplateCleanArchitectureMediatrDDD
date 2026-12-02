using AuthService.Domain.Entities;
using AuthService.Domain.Exceptions;

namespace AuthService.UnitTests.Domain;

public class SubscriberTests
{
    [Fact]
    public void Create_WithValidData_IsActive()
    {
        var subscriber = Subscriber.Create("a@b.com", "A B");

        Assert.True(subscriber.IsActive);
        Assert.NotEqual(Guid.Empty, subscriber.Id);
    }

    [Theory]
    [InlineData("", "name")]
    [InlineData("a@b.com", " ")]
    public void Create_WithMissingData_Throws(string email, string name)
    {
        Assert.Throws<DomainException>(() => Subscriber.Create(email, name));
    }
}
