using HospitalPracticeAccounts.Infrastructure.Ports;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.Account
{
    public class IdentityUserRepository : IIdentityUserRepository
    {
        private readonly UserManager<ApplicationAccount> _userManager;
        public IdentityUserRepository(UserManager<ApplicationAccount> userManager)
        {
            _userManager = userManager;
        }
        public async Task<IdentityResult> AddAsync(ApplicationAccount account, string password)
        {
            var identityResult = await _userManager.CreateAsync(account,password);
            return identityResult;
        }
    }
}
