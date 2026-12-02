using AuthService.Application.Common.Interfaces;
using AuthService.Application.Common.Response;
using AuthService.Application.Features.Article.Commands.PublishArticle;
using AuthService.Domain.Entities;
using AuthService.Domain.Enum;
using NSubstitute;

namespace AuthService.UnitTests.Application;

public class PublishArticleCommandHandlerTests
{
    [Fact]
    public async Task Handle_ExistingArticle_PublishesAndSaves()
    {
        var article = Article.Create("Title", "author@example.com");
        var uow = Substitute.For<IUnitOfWork>();
        uow.ArticleRepository.GetByIdWithSectionsAsync(article.Id, Arg.Any<CancellationToken>()).Returns(article);
        var handler = new PublishArticleCommandHandler(uow);

        var result = await handler.Handle(new PublishArticleCommand(article.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ArticleStatus.Published, article.Status);
        await uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownArticle_ReturnsNotFoundFailure()
    {
        var uow = Substitute.For<IUnitOfWork>();
        uow.ArticleRepository.GetByIdWithSectionsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Article?)null);
        var handler = new PublishArticleCommandHandler(uow);

        var result = await handler.Handle(new PublishArticleCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
