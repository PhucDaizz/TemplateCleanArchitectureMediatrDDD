using AuthService.Domain.Common;
using AuthService.Domain.Exceptions;

namespace AuthService.Domain.Entities
{
    public class Subscriber : AggregateRoot<Guid>
    {
        public string Email { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }

        private Subscriber() { }

        public static Subscriber Create(string email, string fullName)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new DomainException("Email cannot be empty.");
            if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Full name cannot be empty.");

            return new Subscriber
            {
                Id = Guid.NewGuid(),
                Email = email,
                FullName = fullName,
                IsActive = true
            };
        }
    }
}
