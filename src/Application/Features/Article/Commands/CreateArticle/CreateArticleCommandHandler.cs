using AuthService.Application.Common.Interfaces;
using AuthService.Application.Common.Response;
using AuthService.Application.DTOs;
using AuthService.Application.Mappings;
using MediatR;

namespace AuthService.Application.Features.Article.Commands.CreateArticle
{
    public class CreateArticleCommandHandler : IRequestHandler<CreateArticleCommand, Result<ArticleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateArticleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ArticleDto>> Handle(CreateArticleCommand request, CancellationToken cancellationToken)
        {
            var article = Domain.Entities.Article.Create(request.Title, request.AuthorEmail);

            await _unitOfWork.ArticleRepository.AddAsync(article, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(article.ToDto());
        }
    }
}
