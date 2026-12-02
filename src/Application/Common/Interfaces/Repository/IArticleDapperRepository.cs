using AuthService.Application.DTOs;

namespace AuthService.Application.Common.Interfaces.Repository
{
    public interface IArticleDapperRepository
    {
        Task<IEnumerable<ArticleDto>> GetArticlesByStatusAsync(string status, CancellationToken cancellationToken = default);
        Task InsertArticleAsync(ArticleDto article, CancellationToken cancellationToken = default);
    }
}
