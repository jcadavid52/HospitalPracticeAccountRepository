using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.ValueObjects;

namespace HospitalPracticeAccounts.Domain.Entities
{
    public class Account : DomainEntity
    {
        public required FullName FullName { get; init; }

        public required Document Document { get; init; }

        public required Email Email { get; init; }

        public required PhoneNumber PhoneNumber { get; init; }

        public required Address Address { get; init; }

        public required Age Age { get; init; }

        public required Password Password { get; init; }

        public bool IsActive { get; private set; } = true;

        public void Deactivate() => IsActive = false;

        public static void ValidateExistenceByDocument(string? document)
        {
            if (document != null)
                throw new ExistenceDocumentException($"el documento '{document}' ya se encuentra registrado");
        }
    }
}