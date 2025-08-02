using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    [Repository]
    public class AccountRepository(UserManager<ApplicationAccount> userManager) : IAccountRepository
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

        public async Task<CreateAccountResponseDto> CreateAsync(Account account)
        {
            var applicationAccount = ApplicationAccount.FromDomainToAccountIdentity(account);
            var identityResult = await userManager.CreateAsync(applicationAccount,account.Password.Value);

            if(identityResult.Succeeded)
                account.Id = Guid.Parse(applicationAccount.Id);

            return identityResult.Succeeded
                ? CreateAccountResponseDto.Success()
                : CreateAccountResponseDto.Failure(identityResult.Errors.Select(error => new AccountErrorDto(error.Code, error.Description)));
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
    }
}