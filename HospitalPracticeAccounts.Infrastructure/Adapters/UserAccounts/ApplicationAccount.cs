using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; private set; } = default!;

        public string Document { get; private set; } = default!;

        public string _DocumentType { get; private set; } = default!;

        public string Address { get; private set; } = default!;

        public int Age { get; private set; }

        public DateOnly BirthDate { get; private set; }

        public static ApplicationAccount FromDomainToAccountIdentity(Account account)
        {
            return new ApplicationAccount
            {
                FullName = account.FullName.Value,
                Document = account.Document.Value,
                Email = account.Email.Value,
                BirthDate = account.Birthdate.Value,
                _DocumentType = account.DocumentType.Value,
                PhoneNumber = account.PhoneNumber.Value,
                Address = account.Address.Value,
                Age = account.Age.Value,
                UserName = account.Email.Value
            };
        }
        public static Account FromAccountIdentityToAccount(ApplicationAccount accountIdentity,string? password = null)
        {
            return new Account
            {
                Id = Guid.Parse(accountIdentity.Id),
                FullName = new FullName(accountIdentity.FullName),
                Document = new Document(accountIdentity.Document),
                DocumentType = DocumentType.From(accountIdentity._DocumentType),
                Birthdate = new BirthDate(accountIdentity.BirthDate),
                Email = new Email(accountIdentity.Email!),
                PhoneNumber = new PhoneNumber(accountIdentity.PhoneNumber!),
                Address = new Address(accountIdentity.Address),
                Age = new Age(new BirthDate(accountIdentity.BirthDate).GetAge()),
                Password = new Password(password ?? accountIdentity.PasswordHash!),
            };
        }
    }
}