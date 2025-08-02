using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; private set; } = default!;
        public string Document { get; private set; } = default!;
        public string Address { get; private set; } = default!;
        public int Age { get; private set; }

        public static ApplicationAccount FromDomainToAccountIdentity(Account account)
        {
            return new ApplicationAccount
            {
                FullName = account.FullName.Value,
                Document = account.Document.Value,
                Email = account.Email.Value,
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
                Email = new Email(accountIdentity.Email!),
                PhoneNumber = new PhoneNumber(accountIdentity.PhoneNumber!),
                Address = new Address(accountIdentity.Address),
                Age = new Age(accountIdentity.Age),
                Password = new Password(password ?? accountIdentity.PasswordHash!),
            };
        }
    }
}