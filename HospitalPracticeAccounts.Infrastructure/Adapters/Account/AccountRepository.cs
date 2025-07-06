using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.Ports;

namespace HospitalPracticeAccounts.Infrastructure.Adapters.Account
{
    [Repository]
    public class AccountRepository : IAccountRepository
    {
        private readonly IIdentityUserRepository _identityUserRepository;
        public AccountRepository(IIdentityUserRepository identityUserRepository)
        {
            _identityUserRepository = identityUserRepository;
        }
        public async Task<Domain.Entities.Account> AddAsync(Domain.Entities.Account account)
        {
            var applicationAccount = ApplicationAccount.FromDomain(account);
            var resultRegister = await _identityUserRepository.AddAsync(applicationAccount,account.Password);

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
