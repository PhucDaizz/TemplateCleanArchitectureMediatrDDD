using AuthService.Application.Common.Response;
using AuthService.Application.DTOs;
using MediatR;

namespace AuthService.Application.Features.Article.Commands.PublishArticle
{
    public class PublishArticleCommand : IRequest<Result<ArticleDto>>
    {
        public PublishArticleCommand(Guid articleId)
        {
            ArticleId = articleId;
        }

        public Guid ArticleId { get; set; }
    }
}
