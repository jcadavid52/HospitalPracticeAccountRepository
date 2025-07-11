using HospitalPracticeAccounts.Infrastructure.Ports;
using Microsoft.AspNetCore.Identity;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    public class IdentityUserRepository : IIdentityUserRepository
    {
        private readonly UserManager<ApplicationAccount> _userManager;

        public IdentityUserRepository(UserManager<ApplicationAccount> userManager)
        {
            _userManager = userManager;
        }

        public Task<ApplicationAccount?> GetByIdAsync(string id) => _userManager.FindByIdAsync(id);

        public async Task<ApplicationAccount?> GetByEmailAsync(string email) => await _userManager.FindByEmailAsync(email);

        public async Task<bool> LoginAsync(ApplicationAccount account, string password) => await _userManager.CheckPasswordAsync(account, password);

        public async Task<IdentityResult> AddAsync(ApplicationAccount account, string password) => await _userManager.CreateAsync(account, password);
    }
}