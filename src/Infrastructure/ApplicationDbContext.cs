using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Common;
using AuthService.Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure
{
    public class ApplicationDbContext: DbContext, IApplicationDbContext
    {
        private readonly IDomainEventService _domainEventService;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDomainEventService domainEventService) : base(options)
        {
            _domainEventService = domainEventService;
        }
        
        public DbSet<Article> Articles { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }

        public IQueryable<Article> ArticlesQuery => Articles.AsQueryable();
        public IQueryable<Section> SectionsQuery => Sections.AsQueryable();
        public IQueryable<Subscriber> SubscriberQuery => Subscribers.AsQueryable();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // write your customizations here    
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // MassTransit transactional outbox tables
            modelBuilder.AddInboxStateEntity();
            modelBuilder.AddOutboxMessageEntity();
            modelBuilder.AddOutboxStateEntity();
        }

        /// <summary>
        /// Domain events are dispatched BEFORE saving, so any integration event they publish is written
        /// to the MassTransit outbox in the same transaction as the aggregate changes.
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await DispatchDomainEventsAsync(cancellationToken);

            return await base.SaveChangesAsync(cancellationToken);
        }

        private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                var aggregates = ChangeTracker
                    .Entries<IHasDomainEvent>()
                    .Select(x => x.Entity)
                    .Where(x => x.DomainEvents.Count > 0)
                    .ToList();

                if (aggregates.Count == 0)
                    return;

                var domainEvents = aggregates.SelectMany(x => x.DomainEvents).ToList();
                aggregates.ForEach(x => x.ClearDomainEvents());

                foreach (var domainEvent in domainEvents)
                {
                    await _domainEventService.PublishAsync(domainEvent, cancellationToken);
                }
            }
        }
    }
}
