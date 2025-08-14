using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    [Repository]
    public class AccountRepository(UserManager<ApplicationAccount> userManager, RoleManager<IdentityRole> roleManager) : IAccountRepository
    {
        public async Task<Account?> GetByIdAsync(string id)
        {
            var accountIdentity = await userManager.FindByIdAsync(id);

            if (accountIdentity is null) return null;

            var account = ApplicationAccount.FromAccountIdentityToAccount(accountIdentity);

            return account;
        }

        public async Task<Account?> GetByUsernameAsync(string userName)
        {
            var accountIdentity = await userManager.FindByEmailAsync(userName);

            if (accountIdentity is null) return null;

            var account = ApplicationAccount.FromAccountIdentityToAccount(accountIdentity);

            return account;
        }

        public async Task<string?> GetDocumentAsync(string document)
        {
            var documentResult = await userManager.Users
                                       .Where(userAccount => userAccount.Document == document)
                                       .Select(userAccount => userAccount.Document)
                                       .FirstOrDefaultAsync();

            return documentResult ?? null;
        }

        public IEnumerable<string> GetRolesByUserAsync(string accountId)
        {
            var accountIdentity = userManager.FindByIdAsync(accountId).Result;
            if (accountIdentity is null) return [];
            var roles = userManager.GetRolesAsync(accountIdentity).Result;
            return roles;
        }

        public async Task<IdentityResultDto> CreateAsync(Account account)
        {
            var applicationAccount = ApplicationAccount.FromDomainToAccountIdentity(account);
            var identityResult = await userManager.CreateAsync(applicationAccount,account.Password.Value);

            if(identityResult.Succeeded)
                account.Id = Guid.Parse(applicationAccount.Id);

            return identityResult.Succeeded
                ? IdentityResultDto.Success()
                : IdentityResultDto.Failure(identityResult.Errors.Select(error => new AccountErrorDto(error.Code, error.Description)));
        }

        public async Task<Account?> LoginAsync(string userName, string password)
        {
            var applicationAccount = await userManager.FindByEmailAsync(userName);

            if(applicationAccount == null) return null;

            var passwordChecked = await userManager.CheckPasswordAsync(applicationAccount, password);

            if (!passwordChecked) return null;

            var account = ApplicationAccount.FromAccountIdentityToAccount(applicationAccount);

            return account;
        }

        public async Task<IdentityResultDto> AssignRoleAsync(string accountId, string roleName)
        {
            var accountIdentity = await userManager.FindByIdAsync(accountId);

            if (accountIdentity is null)
                return IdentityResultDto.Failure([new AccountErrorDto("NotFound", "Cuenta no encontrada")]);

            var identityResult = await userManager.AddToRoleAsync(accountIdentity, roleName);
            return identityResult.Succeeded
               ? IdentityResultDto.Success()
               : IdentityResultDto.Failure(identityResult.Errors.Select(error => new AccountErrorDto(error.Code, error.Description)));
        }

        public async Task<IdentityResultDto> CreateRoleAsync(string roleName)
        {
           var identityResult = await roleManager.CreateAsync(new IdentityRole(roleName));

            return identityResult.Succeeded
              ? IdentityResultDto.Success()
              : IdentityResultDto.Failure(identityResult.Errors.Select(error => new AccountErrorDto(error.Code, error.Description)));
        }

        public async Task<bool> RoleExistsAsync(string roleName) => await roleManager.RoleExistsAsync(roleName);
    }
}