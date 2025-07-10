using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountRegisterService(IAccountRepository accountRepository)
    {
        public async Task<Account> ExecuteAsync(Account account)
        {
            var accountResult = await accountRepository.AddAsync(account);
            return accountResult;
        }
    }
}