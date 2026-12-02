using AuthService.Domain.Common;
using AuthService.Domain.Exceptions;

namespace AuthService.Domain.Entities
{
    public class Section : BaseEntity<Guid>
    {
        public Guid ArticleId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Content { get; private set; } = string.Empty;
        public int Order { get; private set; }

        private Section() { }

        internal Section(Guid articleId, string title, string content, int order)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Section title cannot be empty.");

            Id = Guid.NewGuid();
            ArticleId = articleId;
            Title = title;
            Content = content ?? string.Empty;
            Order = order;
        }
    }
}
