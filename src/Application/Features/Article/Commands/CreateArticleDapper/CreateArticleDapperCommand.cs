using AuthService.Application.Common.Response;
using AuthService.Application.DTOs;
using MediatR;

namespace AuthService.Application.Features.Article.Commands.CreateArticleDapper
{
    public class CreateArticleDapperCommand : IRequest<Result<ArticleDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
    }
}
