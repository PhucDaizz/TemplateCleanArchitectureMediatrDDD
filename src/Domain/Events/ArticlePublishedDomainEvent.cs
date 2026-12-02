using AuthService.Domain.Common;
using AuthService.Domain.Enum;

namespace AuthService.Domain.Events
{
    public record ArticlePublishedDomainEvent : DomainEvent
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string AuthorEmail { get; init; } = string.Empty;
        public ArticleStatus ArticleStatus { get; init; }
        public DateTime? PublishedAt { get; init; }
        public int TotalSections { get; init; }
    }
}
