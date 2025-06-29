using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountRegisterService
    {
        private readonly IAccountRepository _accountRepository;
        public AccountRegisterService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }
        public async Task<Account> ExecuteAsync(Account account)
        {
            var accountResult = await _accountRepository.AddAsync(account);
            return accountResult;
        }
    }
}
