using AuthService.Application.Common.Interfaces;
using AuthService.Application.Common.Interfaces.Repository;
using AuthService.Application.Common.Response;
using AuthService.Application.DTOs;
using AuthService.Application.Mappings;
using MediatR;

namespace AuthService.Application.Features.Article.Commands.CreateArticleDapper
{
    /// <summary>
    /// Sample of writing through Dapper (stored procedure) inside a unit-of-work transaction.
    /// The aggregate is created via the domain factory for validation, but persisted only through Dapper.
    /// </summary>
    public class CreateArticleDapperCommandHandler : IRequestHandler<CreateArticleDapperCommand, Result<ArticleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IArticleDapperRepository _articleDapperRepository;

        public CreateArticleDapperCommandHandler(IUnitOfWork unitOfWork, IArticleDapperRepository articleDapperRepository)
        {
            _unitOfWork = unitOfWork;
            _articleDapperRepository = articleDapperRepository;
        }

        public async Task<Result<ArticleDto>> Handle(CreateArticleDapperCommand request, CancellationToken cancellationToken)
        {
            var article = Domain.Entities.Article.Create(request.Title, request.AuthorEmail);
            var dto = article.ToDto();

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _articleDapperRepository.InsertArticleAsync(dto, cancellationToken);
                await _unitOfWork.CommitTransactionAsync();

                return Result.Success(dto);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
