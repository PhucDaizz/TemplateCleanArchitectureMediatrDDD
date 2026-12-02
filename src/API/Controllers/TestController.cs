using AuthService.Application.Common.Interfaces;
using Shared.Contracts.Events;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IIntegrationEventService _eventService;
        private readonly IApplicationDbContext _dbContext;

        public TestController(IIntegrationEventService eventService, IApplicationDbContext dbContext)
        {
            _eventService = eventService;
            _dbContext = dbContext;
        }

        /// <summary>
        /// Simple smoke-test endpoint.
        /// </summary>
        /// <returns>A greeting.</returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello world!");
        }

        /// <summary>
        /// Publishes a sample UserRegisteredEvent through the transactional outbox.
        /// </summary>
        /// <param name="request">Email and full name of the user.</param>
        /// <param name="cancellationToken">Request cancellation token.</param>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Application.DTOs.RegisterRequest request, CancellationToken cancellationToken)
        {
            var userId = Guid.NewGuid();

            var userRegisteredEvent = new UserRegisteredEvent
            {
                UserId = userId,
                Email = request.Email,
                FullName = request.FullName,
                CreatedAt = DateTime.UtcNow
            };

            await _eventService.PublishAsync(userRegisteredEvent, cancellationToken);

            // With the bus outbox enabled, messages are only handed to RabbitMQ once the DbContext is saved.
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { Message = "Registered successfully!", UserId = userId });
        }
    }
}
