namespace Shared.Contracts.Events
{
    public record ArticlePublishedIntegrationEvent
    {
        public Guid ArticleId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string AuthorEmail { get; init; } = string.Empty;
        public int TotalSections { get; init; }
        public DateTime PublishedAt { get; init; }
    }
}
