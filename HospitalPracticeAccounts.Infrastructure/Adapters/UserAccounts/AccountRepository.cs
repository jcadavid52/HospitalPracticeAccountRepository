using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.Ports;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.UserAccounts
{
    [Repository]
    public class AccountRepository(IIdentityUserRepository identityUserRepository) : IAccountRepository
    {
        public async Task<Account> GetByIdAsync(string id)
        {
            var accountIdentity = await identityUserRepository.GetByIdAsync(id) ?? throw new NotFoundException("No se encontró entidad");
            var account = ApplicationAccount.FromAccountIdentityToAccount(accountIdentity);

            return account;
        }

        public async Task<Account> LoginAsync(string username, string password)
        {
            var accountIdentity = await identityUserRepository.GetByEmailAsync(username) ?? throw new NoAuthorizeException("Clave o usuario inválido");
            var access = await identityUserRepository.LoginAsync(accountIdentity, password);

            if(!access)
                throw new NoAuthorizeException("Clave o usuario inválido");

            var account = ApplicationAccount.FromAccountIdentityToAccount(accountIdentity,password);

            return account;
        }

        public async Task<Account> AddAsync(Account account)
        {
            var applicationAccount = ApplicationAccount.FromDomainToAccountIdentity(account);
            var resultRegister = await identityUserRepository.AddAsync(applicationAccount,account.Password.Value);

            if (!resultRegister.Succeeded)
            {
                var errors = resultRegister.Errors.Select(error => new AccountErrorDto(error.Code, error.Description));
                throw new AccountRegisterException("No se pudo hacer el registro",errors);
            }

            account.Id = Guid.Parse(applicationAccount.Id);

            return account;
        }
    }
}