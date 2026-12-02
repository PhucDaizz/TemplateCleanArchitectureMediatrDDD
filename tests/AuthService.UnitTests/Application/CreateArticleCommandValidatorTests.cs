using AuthService.Application.Features.Article.Commands.CreateArticle;

namespace AuthService.UnitTests.Application;

public class CreateArticleCommandValidatorTests
{
    private readonly CreateArticleCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_Passes()
    {
        var result = _validator.Validate(new CreateArticleCommand { Title = "Hello world", AuthorEmail = "a@b.com" });
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "a@b.com")]
    [InlineData("ab", "a@b.com")]
    [InlineData("Valid title", "not-an-email")]
    [InlineData("Valid title", "")]
    public void InvalidCommand_Fails(string title, string email)
    {
        var result = _validator.Validate(new CreateArticleCommand { Title = title, AuthorEmail = email });
        Assert.False(result.IsValid);
    }
}
