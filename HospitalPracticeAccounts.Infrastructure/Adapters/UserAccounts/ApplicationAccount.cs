using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; private set; } = default!;

        public string Document { get; private set; } = default!;

        public string DocumentType { get; private set; } = default!;

        public static ApplicationAccount FromDomainToAccountIdentity(Account account)
        {
            return new ApplicationAccount
            {
                FullName = account.FullName.Value,
                Document = account.Document.Value,
                Email = account.Email.Value,
                DocumentType = account.DocumentType.Value,
                PhoneNumber = account.PhoneNumber.Value,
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
                DocumentType = HospitalPracticeAccounts.Domain.ValueObjects.Account.DocumentType.From(accountIdentity.DocumentType),
                Email = new Email(accountIdentity.Email!),
                PhoneNumber = new PhoneNumber(accountIdentity.PhoneNumber!),
                Password = new Password(password ?? accountIdentity.PasswordHash!),
            };
        }
    }
}