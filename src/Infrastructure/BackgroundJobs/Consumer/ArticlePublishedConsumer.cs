using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace AuthService.Infrastructure.BackgroundJobs.Consumer
{
    public class ArticlePublishedConsumer : IConsumer<ArticlePublishedIntegrationEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<ArticlePublishedConsumer> _logger;

        public ArticlePublishedConsumer(ApplicationDbContext dbContext, ILogger<ArticlePublishedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ArticlePublishedIntegrationEvent> context)
        {
            var message = context.Message;

            var subscriberCount = await _dbContext.Subscribers
                .AsNoTracking()
                .CountAsync(s => s.IsActive, context.CancellationToken);

            // Replace with a real notification (email, push, ...) when building on this template.
            _logger.LogInformation(
                "Article {ArticleId} '{Title}' ({TotalSections} sections) published; notifying {SubscriberCount} active subscribers",
                message.ArticleId, message.Title, message.TotalSections, subscriberCount);
        }
    }
}
