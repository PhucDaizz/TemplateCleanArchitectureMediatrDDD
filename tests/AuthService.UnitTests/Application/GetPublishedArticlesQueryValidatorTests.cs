using AuthService.Application.Features.Article.Queries.GetPublishedArticles;

namespace AuthService.UnitTests.Application;

public class GetPublishedArticlesQueryValidatorTests
{
    private readonly GetPublishedArticlesQueryValidator _validator = new();

    [Theory]
    [InlineData(1, 10, true)]
    [InlineData(0, 10, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 101, false)]
    public void Validate_PagingBounds(int page, int size, bool expected)
    {
        var result = _validator.Validate(new GetPublishedArticlesQuery(page, size));

        Assert.Equal(expected, result.IsValid);
    }
}
