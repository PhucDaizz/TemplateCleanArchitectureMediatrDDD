using AuthService.Domain.Common;
using AuthService.Domain.Enum;
using AuthService.Domain.Events;
using AuthService.Domain.Exceptions;

namespace AuthService.Domain.Entities
{
    public class Article : AggregateRoot<Guid>
    {
        public string Title { get; private set; } = string.Empty;
        public string AuthorEmail { get; private set; } = string.Empty;
        public ArticleStatus Status { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        private readonly List<Section> _sections = new();
        public IReadOnlyCollection<Section> Sections => _sections.AsReadOnly();

        private Article() { }

        public static Article Create(string title, string authorEmail)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(authorEmail))
                throw new DomainException("Author email cannot be empty.");

            return new Article
            {
                Id = Guid.NewGuid(),
                Title = title,
                AuthorEmail = authorEmail,
                Status = ArticleStatus.Draft,
                PublishedAt = null
            };
        }

        public void Publish()
        {
            if (Status == ArticleStatus.Published)
                return;

            if (Status == ArticleStatus.Archived)
                throw new DomainException("Cannot publish an archived article.");

            Status = ArticleStatus.Published;
            PublishedAt = DateTime.UtcNow;

            AddDomainEvent(new ArticlePublishedDomainEvent
            {
                Id = Id,
                Title = Title,
                AuthorEmail = AuthorEmail,
                ArticleStatus = Status,
                PublishedAt = PublishedAt,
                TotalSections = _sections.Count
            });
        }

        public void Archive()
        {
            Status = ArticleStatus.Archived;
        }

        public void AddSection(string title, string content)
        {
            if (Status == ArticleStatus.Archived)
                throw new DomainException("Cannot add sections to an archived article.");

            _sections.Add(new Section(Id, title, content, _sections.Count + 1));
        }
    }
}
