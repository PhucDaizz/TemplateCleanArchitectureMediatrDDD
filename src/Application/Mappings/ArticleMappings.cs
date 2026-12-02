using AuthService.Application.DTOs;

namespace AuthService.Application.Mappings
{
    public static class ArticleMappings
    {
        public static ArticleDto ToDto(this Domain.Entities.Article article) => new()
        {
            Id = article.Id,
            Title = article.Title,
            AuthorEmail = article.AuthorEmail,
            Status = article.Status.ToString(),
            PublishedAt = article.PublishedAt,
            CreatedAt = article.CreatedAt,
            UpdatedAt = article.UpdatedAt
        };
    }
}
