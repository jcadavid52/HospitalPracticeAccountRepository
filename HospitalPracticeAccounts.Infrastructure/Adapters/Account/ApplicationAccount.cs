using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.Account
{
    public class ApplicationAccount:IdentityUser
    {
        public string FullName { get; private set; } = default!;
        public string Address { get; private set; } = default!;
        public int Age { get; private set; }

        public static ApplicationAccount FromDomain(HospitalPracticeAccounts.Domain.Entities.Account account)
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
        public static HospitalPracticeAccounts.Domain.Entities.Account FromAccountIdentity(ApplicationAccount account,string password)
        {

            return new HospitalPracticeAccounts.Domain.Entities.Account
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
