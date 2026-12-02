using AuthService.Application.Common.Interfaces;
using AuthService.Application.Common.Interfaces.Repository;
using AuthService.Application.DTOs;
using Dapper;
using System.Data;

namespace AuthService.Infrastructure.Data.Repositories
{
    public class ArticleDapperRepository : IArticleDapperRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly IUnitOfWork _unitOfWork;

        public ArticleDapperRepository(ISqlConnectionFactory connectionFactory, IUnitOfWork unitOfWork)
        {
            _connectionFactory = connectionFactory;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ArticleDto>> GetArticlesByStatusAsync(string status, CancellationToken cancellationToken = default)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryAsync<ArticleDto>(new CommandDefinition(
                "sp_GetArticlesByStatus",
                new { Status = status },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        }

        public async Task InsertArticleAsync(ArticleDto article, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.Connection.ExecuteAsync(new CommandDefinition(
                "sp_InsertArticle",
                new
                {
                    article.Id,
                    article.Title,
                    article.AuthorEmail,
                    article.Status,
                    article.PublishedAt
                },
                transaction: _unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        }
    }
}
