namespace AuthService.Domain.Common
{
    public interface IHasDomainEvent
    {
        IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
        void ClearDomainEvents();
    }

    /// <summary>
    /// Base class for aggregate roots. Only aggregate roots raise domain events.
    /// </summary>
    public abstract class AggregateRoot<TId> : BaseEntity<TId>, IHasDomainEvent
    {
        private readonly List<IDomainEvent> _domainEvents = new();

        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}
