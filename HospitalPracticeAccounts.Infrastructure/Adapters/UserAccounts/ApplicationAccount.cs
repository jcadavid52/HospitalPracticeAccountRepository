using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; private set; } = default!;
        public string Address { get; private set; } = default!;
        public int Age { get; private set; }

        public static ApplicationAccount FromDomainToAccountIdentity(Account account)
        {
            return new ApplicationAccount
            {
                FullName = account.FullName,
                Email = account.Email,
                PhoneNumber = account.PhoneNumber,
                Address = account.Address,
                Age = account.Age,
                UserName = account.Email
            };
        }
        public static Account FromAccountIdentityToAccount(ApplicationAccount accountIdentity,string? password = null)
        {
            return new Account
            {
                Id = Guid.Parse(accountIdentity.Id),
                FullName = accountIdentity.FullName,
                Email = accountIdentity.Email!,
                PhoneNumber = accountIdentity.PhoneNumber!,
                Address = accountIdentity.Address,
                Age = accountIdentity.Age,
                Password = password ?? accountIdentity.PasswordHash!,
                ConfirmPassword = password ?? accountIdentity.PasswordHash!
            };
        }
    }
}