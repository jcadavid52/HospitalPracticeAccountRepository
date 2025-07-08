using HospitalPracticeAccounts.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; private set; } = default!;
        public string Address { get; private set; } = default!;
        public int Age { get; private set; }

        public static ApplicationAccount FromDomain(Account account)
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
        public static Account FromAccountIdentity(ApplicationAccount account,string password)
        {

            return new Account
            {
                Id = Guid.Parse(account.Id),
                FullName = account.FullName,
                Email = account.Email!,
                PhoneNumber = account.PhoneNumber!,
                Address = account.Address,
                Age = account.Age,
                Password = password,
                ConfirmPassword = password
            };
        }
    }
}