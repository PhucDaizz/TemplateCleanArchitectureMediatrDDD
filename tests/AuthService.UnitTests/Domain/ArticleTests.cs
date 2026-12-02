using AuthService.Domain.Entities;
using AuthService.Domain.Enum;
using AuthService.Domain.Events;
using AuthService.Domain.Exceptions;

namespace AuthService.UnitTests.Domain;

public class ArticleTests
{
    [Fact]
    public void Create_WithValidData_ReturnsDraftArticle()
    {
        var article = Article.Create("Clean Architecture", "author@example.com");

        Assert.NotEqual(Guid.Empty, article.Id);
        Assert.Equal(ArticleStatus.Draft, article.Status);
        Assert.Null(article.PublishedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyTitle_Throws(string title)
    {
        Assert.Throws<DomainException>(() => Article.Create(title, "author@example.com"));
    }

    [Fact]
    public void Publish_FromDraft_SetsStatusAndRaisesEvent()
    {
        var article = Article.Create("Title", "author@example.com");

        article.Publish();

        Assert.Equal(ArticleStatus.Published, article.Status);
        Assert.NotNull(article.PublishedAt);
        var evt = Assert.IsType<ArticlePublishedDomainEvent>(Assert.Single(article.DomainEvents));
        Assert.Equal(article.Id, evt.Id);
    }

    [Fact]
    public void Publish_WhenAlreadyPublished_IsIdempotent()
    {
        var article = Article.Create("Title", "author@example.com");
        article.Publish();
        article.ClearDomainEvents();

        article.Publish();

        Assert.Empty(article.DomainEvents);
    }

    [Fact]
    public void Publish_WhenArchived_Throws()
    {
        var article = Article.Create("Title", "author@example.com");
        article.Archive();

        Assert.Throws<DomainException>(() => article.Publish());
    }

    [Fact]
    public void AddSection_AddsToCollection()
    {
        var article = Article.Create("Title", "author@example.com");

        article.AddSection("Intro", "Hello");

        Assert.Single(article.Sections);
    }
}
