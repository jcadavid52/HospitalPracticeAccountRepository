using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

namespace HospitalPracticeAccounts.Domain.Entities
{
    public class Account : DomainEntity
    {
        public required FullName FullName { get; init; }

        public required DocumentType DocumentType { get; init; }

        public required Document Document { get; init; }

        public required Email Email { get; init; }

        public required PhoneNumber PhoneNumber { get; init; }

        public required Address Address { get; init; }

        public required Age Age { get; init; }

        public required Password Password { get; init; }

        public required BirthDate Birthdate { get; init; }

        public bool IsActive { get; private set; } = true;
    }
}