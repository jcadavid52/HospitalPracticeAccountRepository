using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.Account
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; init; } = default!;
        public string Address { get; init; } = default!;
        public int Age { get; init; }
        public static ApplicationAccount FromDomain(HospitalPracticeAccounts.Domain.Entities.Account account)
        {

            return new ApplicationAccount
            {
                FullName = account.FullName,
                Email = account.Email,
                PhoneNumber = account.PhoneNumber,
                Address = account.Address,
                Age = account.Age
            };
        }
    }
}
