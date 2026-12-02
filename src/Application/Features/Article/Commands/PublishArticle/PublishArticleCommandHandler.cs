using AuthService.Application.Common.Errors;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.Common.Response;
using AuthService.Application.DTOs;
using AuthService.Application.Mappings;
using MediatR;

namespace AuthService.Application.Features.Article.Commands.PublishArticle
{
    public class PublishArticleCommandHandler : IRequestHandler<PublishArticleCommand, Result<ArticleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PublishArticleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ArticleDto>> Handle(PublishArticleCommand request, CancellationToken cancellationToken)
        {
            var article = await _unitOfWork.ArticleRepository.GetByIdWithSectionsAsync(request.ArticleId, cancellationToken);

            if (article is null)
                return Result.Failure<ArticleDto>(ArticleErrors.NotFound(request.ArticleId));

            article.Publish();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(article.ToDto());
        }
    }
}
