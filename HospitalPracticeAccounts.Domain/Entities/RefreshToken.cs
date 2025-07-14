using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;

namespace HospitalPracticeAccounts.Domain.Entities
{
    public class RefreshToken: DomainEntity
    {
        private string _token = string.Empty;
        private string _userId = string.Empty;

        public required string Token
        {
            get => _token;
            init
            {
                var trimmedValue = value.Trim();

                if (string.IsNullOrEmpty(trimmedValue))
                    throw new PropertieRequiredException($"La propiedad '{nameof(Token)}' es requerida");

                _token = trimmedValue;
            }
        }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; private set; } = DateTime.UtcNow.AddDays(7);
        public bool IsRevoked { get; private set; }
        public string? ReplacedByToken { get; private set; }
        public required string AccountUserId
        {
            get => _userId;
            init
            {
                var trimmedValue = value.Trim();

                if (string.IsNullOrEmpty(trimmedValue))
                    throw new PropertieRequiredException($"La propiedad '{nameof(AccountUserId)}' es requerida");

                _userId = trimmedValue;
            }
        }

        public bool IsExpired() => DateTime.UtcNow >= ExpiresAt;
        public bool IsActive() => !IsRevoked && !IsExpired();
        public void Revoke(string? replacedByToken = null)
        {
            IsRevoked = true;
            ReplacedByToken = replacedByToken;
        }
    }
}