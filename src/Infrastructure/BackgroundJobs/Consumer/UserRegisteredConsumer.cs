using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace AuthService.Infrastructure.BackgroundJobs.Consumer
{
    public class UserRegisteredConsumer : IConsumer<UserRegisteredEvent>
    {
        private readonly ILogger<UserRegisteredConsumer> _logger;

        public UserRegisteredConsumer(ILogger<UserRegisteredConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<UserRegisteredEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("Received UserRegisteredEvent for {Email} (UserId: {UserId})", message.Email, message.UserId);

            // Replace with a real welcome-email flow when building on this template.
            return Task.CompletedTask;
        }
    }
}
