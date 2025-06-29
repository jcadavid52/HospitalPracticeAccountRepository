using HospitalPracticeAccounts.Infrastructure.Adapters.Account;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Ports
{
    public interface IIdentityUserRepository
    {
        Task<IdentityResult> AddAsync(ApplicationAccount account,string password);
    }
}
