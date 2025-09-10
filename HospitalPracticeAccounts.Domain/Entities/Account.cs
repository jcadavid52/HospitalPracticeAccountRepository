using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

namespace HospitalPracticeAccounts.Domain.Entities
{
    public class Account : DomainEntity
    {
        public required FullName FullName { get; init; }

        public required Email Email { get; init; }

        public required Password Password { get; init; }

        public bool IsActive { get; private set; } = true;
    }
}