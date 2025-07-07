using HospitalPracticeAccounts.Infrastructure.Adapters.Account;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Ports
{
    public interface IIdentityUserRepository
    {
        Task<ApplicationAccount?> GetByEmailAsync(string email); 
        Task<bool> LoginAsync(ApplicationAccount account, string password);
        Task<IdentityResult> AddAsync(ApplicationAccount account,string password);
    }
}
