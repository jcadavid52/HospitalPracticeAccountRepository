using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.Account
{
    public class ApplicationAccount:IdentityUser
    {
        public static ApplicationAccount FromDomain(HospitalPracticeAccounts.Domain.Entities.Account account)
        {
            return new ApplicationAccount
            {

            };
        }
    }
}
